using System; using System.Runtime.InteropServices; using System.Text; using System.Data; using System.Security.Cryptography;
public static class SetupDB {
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_open(byte[] p,out IntPtr db);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_prepare_v2(IntPtr db,byte[] sql,int n,out IntPtr st,IntPtr tail);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_step(IntPtr st);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_finalize(IntPtr st);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_column_count(IntPtr st);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_column_name(IntPtr st,int i);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_column_text(IntPtr st,int i);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_errmsg(IntPtr db);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_bind_text(IntPtr st,int i,byte[] v,int n,IntPtr d);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_open_v2(byte[] p,out IntPtr db,int flags,IntPtr vfs);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_close(IntPtr db);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_busy_timeout(IntPtr db,int milliseconds);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_backup_init(IntPtr dest,byte[] dn,IntPtr src,byte[] sn);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_backup_step(IntPtr b,int pages);
 [DllImport("winsqlite3.dll", CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_backup_finish(IntPtr b);
 static IntPtr db; static readonly object DbLock=new object(); static byte[] U(string s){return Encoding.UTF8.GetBytes(s+"\0");}
 static string S(IntPtr p){if(p==IntPtr.Zero)return ""; int n=0;while(Marshal.ReadByte(p,n)!=0)n++;byte[] b=new byte[n];Marshal.Copy(p,b,0,n);return Encoding.UTF8.GetString(b);}
 public static void Close(){lock(DbLock){if(db!=IntPtr.Zero){sqlite3_close(db);db=IntPtr.Zero;}}}
 public static string Hash(string p){byte[] salt=new byte[16];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(salt);using(var k=new Rfc2898DeriveBytes(p,salt,210000,HashAlgorithmName.SHA256))return Convert.ToBase64String(salt)+":"+Convert.ToBase64String(k.GetBytes(32));}
 public static bool Verify(string p,string h){try{var a=h.Split(':');using(var k=new Rfc2898DeriveBytes(p,Convert.FromBase64String(a[0]),210000,HashAlgorithmName.SHA256)){byte[] x=k.GetBytes(32),y=Convert.FromBase64String(a[1]);if(x.Length!=y.Length)return false;int d=0;for(int i=0;i<x.Length;i++)d|=x[i]^y[i];return d==0;}}catch{return false;}}
 public static void Open(string p){lock(DbLock){
  if(db!=IntPtr.Zero){sqlite3_close(db);db=IntPtr.Zero;}
  if(sqlite3_open(U(p),out db)!=0)throw new Exception(S(sqlite3_errmsg(db)));
  // Multiple Bilirkişi Pro windows may share the same local SQLite file.
  // Wait for another process' short write transaction instead of failing immediately.
  sqlite3_busy_timeout(db,15000);
  try{
   Q("PRAGMA foreign_keys=ON");
   Q("PRAGMA journal_mode=WAL");
   Q("PRAGMA synchronous=NORMAL");
   EnsureOutboxSchema();
  }catch{sqlite3_close(db);db=IntPtr.Zero;throw;}
 }}
 public static void EnsureOutboxSchema(){lock(DbLock){
  if(db==IntPtr.Zero)throw new Exception("Veritabanı bağlantısı açık değil.");
  // SQLite table/index namespace is shared. Older preview may have left an
  // index or view named sync_outbox, blocking creation of the queue table.
  var collision=Q("SELECT type FROM sqlite_master WHERE name='sync_outbox' AND type IN ('index','view') LIMIT 1");
  if(collision.Rows.Count>0){
   string type=Convert.ToString(collision.Rows[0]["type"]);
   if(type=="index")Q("DROP INDEX IF EXISTS sync_outbox");
   else if(type=="view")Q("DROP VIEW IF EXISTS sync_outbox");
  }
  Q("CREATE TABLE IF NOT EXISTS sync_outbox(id INTEGER PRIMARY KEY AUTOINCREMENT,entity TEXT NOT NULL,local_id TEXT NOT NULL,operation TEXT NOT NULL,created_at TEXT NOT NULL,attempts INTEGER NOT NULL DEFAULT 0,last_error TEXT)");
  Q("CREATE INDEX IF NOT EXISTS ix_sync_outbox_pending ON sync_outbox(id,attempts)");
 }}
 static void EnsureOutboxBeforeBusinessWrite(){EnsureOutboxSchema();}
 static bool CanFireOutboxTrigger(string sql){
  if(String.IsNullOrEmpty(sql))return false;
  string s=sql.TrimStart();
  bool write=s.StartsWith("INSERT",StringComparison.OrdinalIgnoreCase)||s.StartsWith("UPDATE",StringComparison.OrdinalIgnoreCase)||s.StartsWith("DELETE",StringComparison.OrdinalIgnoreCase)||s.StartsWith("REPLACE",StringComparison.OrdinalIgnoreCase);
  return write&&(s.IndexOf("cases",StringComparison.OrdinalIgnoreCase)>=0||s.IndexOf("payments",StringComparison.OrdinalIgnoreCase)>=0||s.IndexOf("messages",StringComparison.OrdinalIgnoreCase)>=0);
 }
 public static DataTable Q(string sql,params string[] args){lock(DbLock){
  if(db==IntPtr.Zero)throw new Exception("Veritabanı bağlantısı açık değil.");
  if(CanFireOutboxTrigger(sql))EnsureOutboxBeforeBusinessWrite();
  // A stale legacy trigger can still reference main.sync_outbox even after startup
  // checks (for example, when an old backup is opened or a prior migration was interrupted).
  // Recover on the exact SQLite error and retry the ORIGINAL statement once.
  for(int attempt=0;attempt<2;attempt++){
   IntPtr st=IntPtr.Zero;
   int prep=sqlite3_prepare_v2(db,U(sql),-1,out st,IntPtr.Zero);
   if(prep!=0){
    string prepareError=S(sqlite3_errmsg(db));
    if(attempt==0 && prepareError.IndexOf("no such table: main.sync_outbox",StringComparison.OrdinalIgnoreCase)>=0){
     EnsureOutboxBeforeBusinessWrite();continue;
    }
    throw new Exception(prepareError);
   }
   bool retry=false;
   try{
    for(int i=0;i<args.Length;i++){byte[] b=U(args[i]??"");if(sqlite3_bind_text(st,i+1,b,b.Length-1,new IntPtr(-1))!=0)throw new Exception("Bind error");}
    DataTable t=new DataTable();int n=sqlite3_column_count(st);
    for(int i=0;i<n;i++)t.Columns.Add(S(sqlite3_column_name(st,i)));
    int rc;
    while((rc=sqlite3_step(st))==100){object[] a=new object[n];for(int i=0;i<n;i++)a[i]=S(sqlite3_column_text(st,i));t.Rows.Add(a);}
    if(rc==101)return t;
    string stepError=S(sqlite3_errmsg(db));
    if(attempt==0 && stepError.IndexOf("no such table: main.sync_outbox",StringComparison.OrdinalIgnoreCase)>=0)retry=true;
    else throw new Exception(stepError);
   }finally{if(st!=IntPtr.Zero)sqlite3_finalize(st);}
   if(retry){EnsureOutboxBeforeBusinessWrite();continue;}
  }
  throw new Exception("Senkronizasyon kuyruğu otomatik onarıldı ancak işlem tekrar başarısız oldu.");
 }}
 public static void Snapshot(string from,string to){lock(DbLock){
 IntPtr live=db; IntPtr src=IntPtr.Zero; IntPtr dst=IntPtr.Zero;
 try { if(sqlite3_open_v2(U(from),out src,1,IntPtr.Zero)!=0)throw new Exception(S(sqlite3_errmsg(src)));
 if(sqlite3_open_v2(U(to),out dst,6,IntPtr.Zero)!=0)throw new Exception(S(sqlite3_errmsg(dst)));
 sqlite3_busy_timeout(src,30000);sqlite3_busy_timeout(dst,30000);
 IntPtr b=sqlite3_backup_init(dst,U("main"),src,U("main"));if(b==IntPtr.Zero)throw new Exception(S(sqlite3_errmsg(dst)));
 int rc=0,finish=0;try{for(int i=0;i<300;i++){rc=sqlite3_backup_step(b,-1);if(rc==101)break;if(rc!=5 && rc!=6)break;System.Threading.Thread.Sleep(100);}}finally{finish=sqlite3_backup_finish(b);}
 if(rc!=101 || finish!=0)throw new Exception("SQLite backup: "+rc+" / "+finish+" "+S(sqlite3_errmsg(dst)));
 db=dst;var check=Q("PRAGMA integrity_check");if(check.Rows.Count!=1 || (string)check.Rows[0][0]!="ok")throw new Exception("SQLite integrity_check failed");
 Q("SELECT id,name,hash,role FROM users LIMIT 0");Q("SELECT id,court,file,received,delivered,expected,note,clerk,prosecutor,clerk_phone,duration_days FROM cases LIMIT 0");Q("SELECT id,case_id,paid,amount,note FROM payments LIMIT 0");if(Q("PRAGMA foreign_key_check").Rows.Count!=0)throw new Exception("Yedekte ilişkisi bozuk kayıtlar var.");
 }finally{db=live;if(dst!=IntPtr.Zero)sqlite3_close(dst);if(src!=IntPtr.Zero)sqlite3_close(src);}
 }}
 public static void CheckBackupOwner(string path,string sicil){lock(DbLock){IntPtr live=db,src=IntPtr.Zero;try{if(sqlite3_open_v2(U(path),out src,1,IntPtr.Zero)!=0)throw new Exception("Yedek açılamadı.");db=src;var exists=Q("SELECT name FROM sqlite_master WHERE type='table' AND name='local_data_owner'");if(exists.Rows.Count>0){var o=Q("SELECT sicil FROM local_data_owner WHERE id=1");if(o.Rows.Count==1 && (string)o.Rows[0][0]==sicil)return;throw new Exception("Yedek farklı sicile ait veya sahipliği belirsiz.");}var u=Q("SELECT name FROM users");if(u.Rows.Count!=1||(string)u.Rows[0][0]!=sicil)throw new Exception("Eski yedeğin sicil sahipliği doğrulanamadı.");}finally{db=live;if(src!=IntPtr.Zero)sqlite3_close(src);}}}
 public static void RestoreLive(string path){lock(DbLock){IntPtr src=IntPtr.Zero;try{
   if(sqlite3_open_v2(U(path),out src,1,IntPtr.Zero)!=0)throw new Exception("Yedek açılamadı.");
   sqlite3_busy_timeout(src,30000);sqlite3_busy_timeout(db,30000);
   IntPtr b=sqlite3_backup_init(db,U("main"),src,U("main"));if(b==IntPtr.Zero)throw new Exception(S(sqlite3_errmsg(db)));
   int rc=0,fin=0;try{for(int i=0;i<300;i++){rc=sqlite3_backup_step(b,-1);if(rc==101)break;if(rc!=5 && rc!=6)break;System.Threading.Thread.Sleep(100);}}finally{fin=sqlite3_backup_finish(b);}
   if(rc!=101||fin!=0)throw new Exception("Geri yükleme başarısız: "+rc+" / "+fin);
   // Normalize legacy queue schema through the same collision-aware migration used at startup.
   EnsureOutboxSchema();
   var integrity=Q("PRAGMA integrity_check");
   if(integrity.Rows.Count!=1 || Convert.ToString(integrity.Rows[0][0])!="ok")throw new Exception("Geri yüklenen veritabanı bütünlük kontrolünü geçemedi.");
   if(Q("PRAGMA foreign_key_check").Rows.Count!=0)throw new Exception("Geri yüklenen veritabanında ilişki hatası bulundu.");
  }finally{if(src!=IntPtr.Zero)sqlite3_close(src);}}}
 public static DataTable[] ReadLegacy(string path){lock(DbLock){IntPtr live=db,old=IntPtr.Zero;try{if(sqlite3_open_v2(U(path),out old,1,IntPtr.Zero)!=0)throw new Exception("Eski veritabanı açılamadı.");db=old;Q("BEGIN");if((string)Q("PRAGMA integrity_check").Rows[0][0]!="ok")throw new Exception("Eski veritabanı bozuk.");if(Q("PRAGMA foreign_key_check").Rows.Count!=0)throw new Exception("Eski veritabanında ilişki hatası var.");var cases=Q("SELECT id,court,file,received,delivered,expected,note,clerk,prosecutor,clerk_phone,duration_days FROM cases");var payments=Q("SELECT case_id,paid,amount,note FROM payments ORDER BY id");Q("COMMIT");return new[]{cases,payments};}finally{db=live;if(old!=IntPtr.Zero)sqlite3_close(old);}}}
}