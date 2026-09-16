using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using System.Globalization;

namespace KSPOTHelper.License
{
    /// <summary>
    /// 라이선스 파일 복호화
    /// </summary>
    public class LicenseFileHelper
    {
        /// <summary>
        /// 암호화 된 라이선스 파일 복호화
        /// </summary>
        /// <param name="licensePath">라이선스 파일 경로</param>
        /// <returns></returns>
        public static LicenseFileStruct LoadLicenseExecute(string licensePath)
        {
            // 예외처리
            if (File.Exists(licensePath) == false)
                return new LicenseFileStruct();

            // 라이선스 파일 복호화
            string data = string.Empty;
            using (StreamReader sr = new StreamReader(licensePath))
            {
                int c;
                while (true)
                {
                    c = sr.Read();
                    if (c == -1) break;
                    data += ((char)c).ToString();
                }
            }
            string dataDecrypt = KSPOTHelper.License.EncryptHelper.DecryptAES(data);
            string[] datas = dataDecrypt.Split('|');

            // 예외처리
            if (datas.Length < 5)
                return new LicenseFileStruct();

            LicenseFileStruct licenseInfo = new LicenseFileStruct();
            licenseInfo.lic_key = datas[0];
            licenseInfo.lic_type_cm = datas[1];
            licenseInfo.pc_key = datas[2];
            licenseInfo.active_dt = Convert.ToDateTime(datas[3]);
            licenseInfo.expire_dt = Convert.ToDateTime(datas[4]);

            // 구조체 개수 확인
            int LicenseFileStructCount = typeof(LicenseFileStruct).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Length;
            // 라이선스 파일에 최근 접속시간 데이터가 있는경우 출력(예외처리)
            DateTime licenseDate = datas.Length < 6 ? DateTime.Now : Convert.ToDateTime(datas[5]);
            // 데이터의 날짜보다 현재 날짜가 나중이면 현재 날짜 출력(기본값: 현재날짜)
            licenseDate = licenseDate > DateTime.Now ? licenseDate : DateTime.Now;
            licenseInfo.last_updt_dt = datas.Length == LicenseFileStructCount ? licenseDate : DateTime.Now;
            // 라이선스 파일에 라이선스 상태 데이터가 있는경우 출력(예외처리)
            licenseInfo.lic_status = datas.Length < 7 ? LicenseStatus.Valid.ToDescription() : datas[6];

            return licenseInfo;
        }

        /// <summary>
        /// 파일 데이터 그대로 반환
        /// </summary>
        /// <param name="licensePath">라이선스 파일 경로</param>
        /// <returns></returns>
        public static LicenseFileStruct LoadLicenseFile(string licensePath)
        {
            // 예외처리
            if (File.Exists(licensePath) == false)
                return new LicenseFileStruct();

            // 라이선스 파일 복호화
            string data = string.Empty;
            using (StreamReader sr = new StreamReader(licensePath))
            {
                int c;
                while (true)
                {
                    c = sr.Read();
                    if (c == -1) break;
                    data += ((char)c).ToString();
                }
            }
            string dataDecrypt = KSPOTHelper.License.EncryptHelper.DecryptAES(data);
            string[] datas = dataDecrypt.Split('|');

            // 예외처리
            if (datas.Length < 5)
                return new LicenseFileStruct();

            LicenseFileStruct licenseInfo = new LicenseFileStruct();
            licenseInfo.lic_key = datas[0];
            licenseInfo.lic_type_cm = datas[1];
            licenseInfo.pc_key = datas[2];
            licenseInfo.active_dt = Convert.ToDateTime(datas[3]);
            licenseInfo.expire_dt = Convert.ToDateTime(datas[4]);
            licenseInfo.last_updt_dt = datas.Length < 6 ? DateTime.MinValue : Convert.ToDateTime(datas[5]);
            licenseInfo.lic_status = datas.Length < 7 ? LicenseStatus.Unknown.ToDescription() : datas[6];

            return licenseInfo;
        }

        /// <summary>
        /// 라이선스 데이터를 암호화하여 파일 생성
        /// </summary>
        /// <param name="licensePath">라이선스 파일 경로</param>
        /// <param name="newLicenseInfo">라이선스 정보</param>
        /// <param name="fileStatus">라이선스 파일 상태</param>
        /// <returns></returns>
        public static bool CreateLicenseFile(string licensePath, LicenseFileStruct newLicenseInfo, string fileStatus = null)
        {
            // 데이터 정리
            string activeDate = newLicenseInfo.active_dt.ToString("yyyy-MM-dd");
            string expireDate = newLicenseInfo.expire_dt.ToString("yyyy-MM-dd");

            // 정상 실행의 경우에만 현재날짜 반영
            fileStatus = string.IsNullOrEmpty(fileStatus) == true ? newLicenseInfo.lic_status : fileStatus;
            DateTime licenseDate = newLicenseInfo.last_updt_dt > DateTime.Now ? newLicenseInfo.last_updt_dt : DateTime.Now;
            string lastUpdateDate = fileStatus.Equals(LicenseStatus.Valid.ToDescription()) ? licenseDate.ToString("F", new CultureInfo("en-US")) : newLicenseInfo.last_updt_dt.ToString("F", new CultureInfo("en-US"));

            // 데이터 암호화
            string data = $"{newLicenseInfo.lic_key}|{newLicenseInfo.lic_type_cm}|{newLicenseInfo.pc_key}|{activeDate}|{expireDate}|{lastUpdateDate}|{fileStatus}";
            string dataEncrypt = KSPOTHelper.License.EncryptHelper.EncryptAES(data);

            // 대상 디렉토리가 존재하지 않으면 생성
            string licenseDirectory = Path.GetDirectoryName(licensePath);
            if (Directory.Exists(licenseDirectory) == false)
                Directory.CreateDirectory(licenseDirectory);

            // 파일작성 및 txt 저장 LICENSE_PATH(덮어쓰기)
            using (StreamWriter sw = new StreamWriter(licensePath))
                sw.Write(dataEncrypt);

            return true;
        }
    }
}
