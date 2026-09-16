using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace KSPOT.Helpers.Database
{
    class SQLiteCopyDB
    {
        SQLiteSingleton instance;
        // DB 연결
        SQLQueryExecute conn_use;
        SQLQueryExecute conn_sys;

        public static string alertText { get; set; } = string.Empty;

        /// <summary>
        /// System Database/Use Database 비교
        /// </summary>
        public SQLiteCopyDB()
        {
            instance = SQLiteSingleton.Instance;
            // DB 연결
            conn_use = new SQLQueryExecute(instance.DATABASE_SOURCE);
            conn_sys = new SQLQueryExecute(instance.DATABASE_SYSTEM);
        }

        /// <summary>
        /// Database 버전 비교
        /// </summary>
        public void DBUpdate()
        {
            CopyDatabase();

            // SYSTEM 테이블에 VERSION 정보 비교
            // SYSTEM 테이블보다 VERSION 정보 적거나, 버전이 낮으면 DB 전체 교체
            if (CompareDatabaseVersionClear()) { }
            else
            {
                // 안정적인 실행을 위해 데이터베이스 초기화가 필요합니다\n데이터베이스 초기화를 진행하시겠습니까?\n\n(주의: 이전에 저장한 정보들은 저장되지 않습니다)
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\n데이터베이스 업데이트를 실행하시겠습니까?\n\n(이전에 저장한 정보들은 저장되지 않습니다
                DialogResult dr = XtraMessageBox.Show("A database update is required for stable execution. Do you want to update the database?\n\n(Previously saved information will not be preserved.)", "notice", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes") { ChagneDatabase(); }
                //else { Application.Exit(); } // 강제 종료
            }

            // SYSTEM 테이블에 VERSION 정보 비교
            // SYSTEM 테이블의 컬럼 수 비교
            if (CompareDatabaseVersion()) { }
            else
            {
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\nn데이터베이스 업데이트를 실행하시겠습니까?
                // A database update is required for stable execution. Do you want to execute the database update?
                UpdateDatabaseVersion();
            }
        }

        /// <summary>
        /// Database 일치 비교
        /// </summary>
        public void DBChange()
        {
            CopyDatabase();

            // SYSTEM 테이블에 대한 컬럼 수 비교
            if (CompareDatabaseTable()) { }
            else
            {
                // 현재DB와 시스템DB의 테이블 형식이 다릅니다\n신규DB를 설치하겠습니까?\n\n(설치하지 않으면 오류가 발생할 수 있습니다
                // 안정적인 실행을 위해 데이터베이스 업데이트가 필요합니다\n데이터베이스 업데이트를 실행하시겠습니까?\n\n(이전에 저장한 정보들은 저장되지 않습니다
                DialogResult dr = XtraMessageBox.Show("A database update is required for stable execution. Do you want to update the database?\n\n(Previously saved information will not be preserved.)", "notice", MessageBoxButtons.YesNo);
                if (dr.ToString() == "Yes") { ChagneDatabase(); }
            }
        }

        private void CopyDatabase()
        {
            string copy;
            FileInfo copy_info;

            // DB 확인: 경로나 DB파일이 없는 경우
            // [System > Database]에 있는 DB를 [Database] 경로로 복사

            // 1. 경로 확인
            string folderPath = Application.StartupPath + "/" + instance.RESOURCE_DIR;
            DirectoryInfo folder = new DirectoryInfo(folderPath);
            if (folder.Exists == false)
            {
                // 1-1. 경로 생성
                folder.Create();
            }

            // 2. 파일 확인
            string path = Application.StartupPath + "/" + instance.RESOURCE_DIR;
            FileInfo file = new FileInfo(path + instance.DATABASE_NAME);
            if (file.Exists == false)
            {
                // 2-1. 파일 복사: DB 파일
                copy = Application.StartupPath + "/" + instance.RESOURCE_SYS_DIR + instance.DATABASE_NAME;
                copy_info = new FileInfo(copy);
                copy_info.CopyTo(path + instance.DATABASE_NAME);

                // 2-2. 파일 복사: SQLITE3 프로그램
                copy = Application.StartupPath + "/" + instance.RESOURCE_SYS_DIR + @"sqlite3.exe";
                copy_info = new FileInfo(copy);
                copy_info.CopyTo(path + @"sqlite3.exe", true);
            }
        }

        private void ChagneDatabase()
        {
            // DB 복사/붙여넣기
            FileInfo copy_info = new FileInfo(instance.RESOURCE_SYS_DIR + instance.DATABASE_NAME);
            copy_info.CopyTo(instance.RESOURCE_DIR + instance.DATABASE_NAME, true);

            // Output 폴더 초기화
            Helpers.DialogManager.deleteDirectory(GlobalVariable.OUTPUT_DIR);
            Helpers.DialogManager.createDirectory(GlobalVariable.OUTPUT_DIR);

            // 데이터베이스 업데이트 완료
            alertText = "Database update completed";
        }

        private void UpdateDatabaseVersion()
        {
            // DB 정보 조회
            DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT VERSION, VERSION_NO, STR_QUERY FROM Z_VERSION ORDER BY VERSION, VERSION_NO; ");
            DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION; ");

            // 버전정보 입력
            string ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_use.Tables[0].Rows[0]["VERSION_NO"].ToString();
            string ver_sys = "";
            string sql_ver = "";
            string sql_save = "";

            // 성공,실패 수 확인
            int cnt_succ = 0;
            int cnt_fail = 0;
            string str_err = "";

            // 데이터테이블(S/Z) 최신화
            // 테이블 생성 쿼리문
            sql_save = " ATTACH '" + instance.RESOURCE_SYS_DIR + instance.DATABASE_NAME + "' AS SYS;";
            foreach (var table in instance.S_TABLE)
            {
                // 테이블 삭제
                try { conn_use.RunQuery("DROP TABLE " + table + ";"); } catch { }

                // 테이블 생성 쿼리문 추가
                //sql_save += " CREATE TABLE " + table + " AS SELECT * FROM SYS." + table + "; ";
                DataSet ds_load = (DataSet)conn_sys.LoadQuery("SELECT SQL FROM SQLITE_MASTER WHERE NAME = '" + table + "' ");
                sql_save += ds_load.Tables[0].Rows[0]["SQL"].ToString() + "; ";
                sql_save += " INSERT OR REPLACE INTO " + table + " SELECT * FROM SYS." + table + "; ";
            }
            conn_use.RunQuery(sql_save);

            // 입력테이블(T) 최신화
            for (int row = 0; row < ds_sys.Tables[0].Rows.Count; row++)
            {
                // SYSDB의 버전정보 전체 조회
                ver_sys = ds_sys.Tables[0].Rows[row]["VERSION"].ToString() + "." + ds_sys.Tables[0].Rows[row]["VERSION_NO"].ToString();

                // SYSDB의 버전이 높을 때
                if (ver_sys.CompareTo(ver_use) > 0)
                {
                    // STR_QUERY 실행 후 버전정보 업그레이드
                    sql_ver = " INSERT INTO Z_VERSION (VERSION, VERSION_NO, STR_QUERY, REG_DATE) "
                            + " VALUES( "
                            + " '" + SQLQueryOption.Insert(ds_sys.Tables[0].Rows[row]["VERSION"].ToString()) + "', "
                            + " '" + SQLQueryOption.Insert(ds_sys.Tables[0].Rows[row]["VERSION_NO"].ToString()) + "', "
                            + " '" + SQLQueryOption.Insert(ds_sys.Tables[0].Rows[row]["STR_QUERY"].ToString()) + "', "
                            + " '" + SQLQueryOption.Insert(DateTime.Now.ToString("yyyy-MM-dd")) + "') ";
                    try
                    {
                        conn_use.SaveQuery(sql_ver);
                        conn_use.SaveQuery(ds_sys.Tables[0].Rows[row]["STR_QUERY"].ToString());
                        cnt_succ++;
                    }
                    catch (Exception err) { cnt_fail++; str_err = err.ToString(); }
                }
            }

            // 업그레이드 완료 후
            ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION FROM Z_VERSION; ");
            ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString();

            if (cnt_succ > 0)
            {
                // 데이터베이스 업데이트 성공\n버전 " + ver_use + "\n(성공: " + cnt_succ + " / 실패: " + cnt_fail + ")
                alertText = "Database update completed. version " + ver_use + "(Success: " + cnt_succ + " / Failure: " + cnt_fail + ")";
            }
            else
            {
                // 데이터베이스 업데이트 실패\n" + str_err
                alertText = "Database update failed " + str_err;
            }
        }

        private bool CompareDatabaseVersion()
        {
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION; ");
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION; ");

                // 버전정보 입력
                string ver_sys = ds_sys.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_sys.Tables[0].Rows[0]["VERSION_NO"].ToString();
                string ver_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString() + "." + ds_use.Tables[0].Rows[0]["VERSION_NO"].ToString();

                if (ver_sys == ver_use) { }
                else { return false; }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"CompareDatabaseVersion Error: {ex.Message}");
                return false;
            }

            return true;
        }

        private bool CompareDatabaseVersionClear()
        {
            try
            {
                // DB 정보 조회
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION; ");
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT MAX(VERSION) AS VERSION, VERSION_NO FROM Z_VERSION; ");

                // SYSTEM DB의 버전 이력 개수가 적으면 초기화
                //int sysCnt = ((DataTable)conn_sys.LoadQueryTable("SELECT * FROM Z_VERSION")).Rows.Count;
                //int useCnt = ((DataTable)conn_use.LoadQueryTable("SELECT * FROM Z_VERSION")).Rows.Count;
                //if (useCnt > sysCnt)
                //    return false;

                // SYSTEM DB 버전이 낮으면 초기화
                //int cnt_sys = Convert.ToInt32(ds_sys.Tables[0].Rows[0]["VERSION"].ToString());
                //int cnt_use = Convert.ToInt32(ds_use.Tables[0].Rows[0]["VERSION"].ToString());
                string[] cnt_sys = ds_sys.Tables[0].Rows[0]["VERSION"].ToString().Replace("V", "").Split('.');
                string[] cnt_use = ds_use.Tables[0].Rows[0]["VERSION"].ToString().Replace("V", "").Split('.');

                if (cnt_sys.Length >= 3 && cnt_use.Length >= 3)
                {
                    int sysMajor = Convert.ToInt32(cnt_sys[0]);
                    int sysMinor = Convert.ToInt32(cnt_sys[1]);
                    int sysRevision = Convert.ToInt32(cnt_sys[2]);
                    int useMajor = Convert.ToInt32(cnt_use[0]);
                    int useMinor = Convert.ToInt32(cnt_use[1]);
                    int useRevision = Convert.ToInt32(cnt_use[2]);

                    if (sysMajor <= useMajor)
                        if (sysMinor <= useMinor)
                            if (sysRevision < useRevision)
                                return false;
                }                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CompareDatabaseVersionClear Error: {ex.Message}");
                return false;
            }

            return true;
        }

        private bool CompareDatabaseTable()
        {
            try
            {
                // 테이블 정보 조회
                DataSet ds_use = (DataSet)conn_use.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME; ");
                DataSet ds_sys = (DataSet)conn_sys.LoadQuery("SELECT * FROM SQLITE_MASTER WHERE TYPE = 'table' ORDER BY NAME; ");

                // SYSTEM 테이블에 대한 컬럼 수 비교
                for (int row = 0; row < ds_sys.Tables[0].Rows.Count; row++)
                {
                    if (ds_sys.Tables[0].Rows[row]["sql"].ToString() == ds_use.Tables[0].Rows[row]["sql"].ToString()) { }
                    else { return false; }
                }
            }
            catch { return false; }

            return true;
        }
    }
}
