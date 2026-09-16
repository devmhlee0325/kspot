using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Net.Http;
using Newtonsoft.Json;
using DevExpress.XtraEditors;
using KSPOT.Views.Concrete;
using KSPOTHelper.License;
using System.Windows.Forms;

namespace KSPOT.Helpers.License
{
    public struct LicenseUpdateStruct
    {
        public string lic_key;
        public string pc_key;
    }

    static class LicenseManager
    {
        private static string _errorText = string.Empty;
        private static string _authMethod = string.Empty;

        // 라이선스 검증
        public static bool verificationLicense()
        {
            // 라이선스 경로에 폴더 생성
            if (Directory.Exists(GlobalVariable.LICENSE_DIR) == false)
                Directory.CreateDirectory(GlobalVariable.LICENSE_DIR);

            // 라이선스 파일 존재여부 확인(v1.2 이하 버전 파일경로 확인)
            if (File.Exists(GlobalVariable.LICENSE_PATH) == false)
            {
                // 이전버전 파일이 있으면 최신버전 경로로 라이선스 파일 이동
                string outputLicensePath = Path.Combine(GlobalVariable.OUTPUT_DIR, "License", "Activation.txt");
                if (File.Exists(outputLicensePath) == true)
                {
                    File.Copy(outputLicensePath, GlobalVariable.LICENSE_PATH);
                    Directory.Delete(Path.GetDirectoryName(outputLicensePath), true);
                }
            }

            // 라이선스 파일 존재여부 확인
            if (System.IO.File.Exists(GlobalVariable.LICENSE_PATH) == true)
            {
                // 라이선스 검증 성공: 로그인 완료
                //if (verificationLicenseFile() == true)
                //    return true;

                // 라이선스 검증 성공: 로그인 완료
                var verificationItem = verificationLicenseFile();
                if (verificationItem.Item1 == true)
                    return true;
                _errorText += verificationItem.Item2;

                // 검증 실패: 오류창 왜 안되는지 알림
                if (string.IsNullOrEmpty(_errorText) == false)
                {
                    XtraMessageBox.Show(_errorText, "notice");
                    _errorText = string.Empty;
                }
            }

            // 새로운 라이선스 등록
            if (addLicenseFile() == true)
            {
                // 새로운 라이선스 검증 성공: 로그인 완료
                //if (verificationLicenseFile() == true)
                //    return true;

                // 새로운 라이선스 검증 성공: 로그인 완료
                var verificationItem = verificationLicenseFile();
                if (verificationItem.Item1 == true)
                    return true;
                _errorText += verificationItem.Item2;
            }

            // 검증 실패: 오류창 왜 안되는지 알림
            if (string.IsNullOrEmpty(_errorText) == false)
            {
                XtraMessageBox.Show(_errorText, "notice");
                _errorText = string.Empty;
            }

            return false;
        }

        // 라이선스 해제 (초기화)
        public static bool deactivateLicense()
        {
            LicenseFileStruct sysLicenseInfo = loadLicenseFile();
            if (sysLicenseInfo.lic_key == null)
            {
                XtraMessageBox.Show("License information does not exist", "notice"); // 라이선스 정보가 없습니다
                return false;
            }

            // 데이터베이스 PC 고유번호 삭제
            if (deactiveLicenseOnline(sysLicenseInfo) == false)
            {
                //XtraMessageBox.Show(_errorText, "notice");
                //_errorText = string.Empty;

                // 아래 문제로 인해 서버에 접근할 수 없습니다. 그래도 이 PC의 라이선스를 해제하시겠습니까?
                string errorText = $"The server cannot be accessed due to the following issue." + Environment.NewLine
                                 + $" → {_errorText}" + Environment.NewLine
                                 + $"Do you still want to deactivate the license on this PC?";
                _errorText = string.Empty;
                DialogResult dr = XtraMessageBox.Show(errorText, "notice", MessageBoxButtons.YesNo);
                if (dr == DialogResult.No) { return false; } // 종료
            }

            // 라이선스 파일 삭제
            //Helpers.DialogManager.deleteDirectory(GlobalVariable.LICENSE_DIR);

            // 라이선스 파일 비활성화
            LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, sysLicenseInfo, LicenseStatus.Disabled.ToDescription());

            return true;
        }

        public static string getPCKey()
        {
            //return SKM.V3.Methods.Helpers.GetMachineCodePI(2);
            return KSPOTHelper.License.MachineCodeHelper.GetMachineCodePI(2);
        }

        public static bool UpdateLicenseFile()
        {
            // 라이선스 파일 복호화
            LicenseFileStruct sysLicenseInfo = LicenseFileHelper.LoadLicenseExecute(GlobalVariable.LICENSE_PATH);

            // 실행한 날짜를 라이선스 파일에 반영
            return LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, sysLicenseInfo);
        }

        #region 라이선스 파일 검증
        // 라이선스 파일 리스트 호출
        private static LicenseFileStruct loadLicenseFile()
        {
            // 예외처리
            if (File.Exists(GlobalVariable.LICENSE_PATH) == false)
                return new LicenseFileStruct();

            // 라이선스 파일 복호화
            LicenseFileStruct sysLicenseInfo = LicenseFileHelper.LoadLicenseExecute(GlobalVariable.LICENSE_PATH);

            // 시스템 License Type 등록
            LicenseModel.SystemLicenseType(sysLicenseInfo);

            // 라이선스 데이터 반환
            return sysLicenseInfo;
        }

        // 라이선스 파일 검증
        /*
        public static bool verificationLicenseFile()
        {
            // 라이선스 파일 리스트
            LicenseFileStruct sysLicenseInfo = loadLicenseFile();

            // 파일 확인
            if (sysLicenseInfo.lic_key == null)
            {
                // 라이선스 파일이 손상되었습니다
                _errorText += "The license file is corrupted." + Environment.NewLine;
                return false;
            }

            // 고유번호가 현재 PC와 일치하는지 확인
            if (!sysLicenseInfo.pc_key.Equals(getPCKey()))
            {
                // 라이선스 정보와 PC 정보가 일치하지 않습니다
                _errorText += "License information does not match PC information" + Environment.NewLine;
                return false;
            }

            // 1 유효한 라이선스인지 확인
            // 2 라이선스 파일의 마지막 접속일시로 현재 시간이 올바른지 확인
            // 3 라이선스 기간 대비 현재 시간 비교
            string fileStatus = sysLicenseInfo.lic_status;
            // 기간제 라이선스 여부 확인
            if (GlobalVariable.licenseType.Equals(LicenseType.Perpetual) == false)
            {
                // 유효한 라이선스 파일인지 확인
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Valid.ToDescription()))
                {
                    // 라이선스 파일에서 마지막 접속일시 확인
                    if (sysLicenseInfo.last_updt_dt > DateTime.Now)
                    {
                        // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                        _errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                        fileStatus = LicenseStatus.Blocked.ToDescription();
                    }
                    // 기간 라이선스: 만료일 현재시간 비교 확인
                    else if (sysLicenseInfo.active_dt > DateTime.Today)
                    {
                        // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                        _errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                        fileStatus = LicenseStatus.Blocked.ToDescription();
                    }
                    else if (sysLicenseInfo.expire_dt < DateTime.Today)
                    {
                        // 라이선스가 만료되었습니다
                        _errorText += "The license has expired." + Environment.NewLine;
                        fileStatus = LicenseStatus.Expired.ToDescription();
                    }
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Disabled.ToDescription()))
                {
                    // 통과: 사용자가 직접 비활성화 한 경우
                    _errorText += "The license has been deactivated." + Environment.NewLine;
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Expired.ToDescription()))
                {
                    // 라이선스가 만료되었습니다
                    _errorText += "The license has expired." + Environment.NewLine;
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Blocked.ToDescription()))
                {
                    // 비정상적인 사용으로 접근이 차단되었습니다
                    _errorText += "Access is blocked due to abnormal usage." + Environment.NewLine;
                }
            }

            // 실행한 날짜를 라이선스 파일에 반영
            LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, sysLicenseInfo, fileStatus);

            // 검증 여부
            return fileStatus.Equals(LicenseStatus.Valid.ToDescription()) ? true : false;
        }*/
        public static (bool, string) verificationLicenseFile()
        {
            // 라이선스 파일 리스트
            LicenseFileStruct sysLicenseInfo = loadLicenseFile();
            string errorText = string.Empty;

            // 파일 확인
            if (sysLicenseInfo.lic_key == null)
            {
                // 라이선스 파일이 손상되었습니다
                errorText = "The license file is corrupted." + Environment.NewLine;
                return (false, errorText);
            }

            // 고유번호가 현재 PC와 일치하는지 확인
            if (!sysLicenseInfo.pc_key.Equals(getPCKey()))
            {
                // 라이선스 정보와 PC 정보가 일치하지 않습니다
                errorText = "License information does not match PC information" + Environment.NewLine;
                return (false, errorText);
            }

            // 1 유효한 라이선스인지 확인
            // 2 라이선스 파일의 마지막 접속일시로 현재 시간이 올바른지 확인
            // 3 라이선스 기간 대비 현재 시간 비교
            string fileStatus = sysLicenseInfo.lic_status;
            // 기간제 라이선스 여부 확인
            if (GlobalVariable.licenseType.Equals(LicenseType.Perpetual) == false)
            {
                // 유효한 라이선스 파일인지 확인
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Valid.ToDescription()))
                {
                    // 라이선스 파일에서 마지막 접속일시 확인
                    if (sysLicenseInfo.last_updt_dt > DateTime.Now)
                    {
                        // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                        errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                        fileStatus = LicenseStatus.Blocked.ToDescription();
                    }
                    // 기간 라이선스: 만료일 현재시간 비교 확인
                    else if (sysLicenseInfo.active_dt > DateTime.Today)
                    {
                        // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                        errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                        fileStatus = LicenseStatus.Blocked.ToDescription();
                    }
                    else if (sysLicenseInfo.expire_dt < DateTime.Today)
                    {
                        // 라이선스가 만료되었습니다
                        errorText += "The license has expired." + Environment.NewLine;
                        fileStatus = LicenseStatus.Expired.ToDescription();
                    }

                    // 실행한 날짜를 라이선스 파일에 반영
                    LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, sysLicenseInfo, fileStatus);
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Disabled.ToDescription()))
                {
                    // 통과: 사용자가 직접 비활성화 한 경우
                    errorText += "The license has been deactivated." + Environment.NewLine;
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Expired.ToDescription()))
                {
                    // 라이선스가 만료되었습니다
                    errorText += "The license has expired." + Environment.NewLine;
                }
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Blocked.ToDescription()))
                {
                    // 비정상적인 사용으로 접근이 차단되었습니다
                    errorText += "Access is blocked due to abnormal usage." + Environment.NewLine;
                }
            }

            // 검증 여부
            bool verificationFlag = fileStatus.Equals(LicenseStatus.Valid.ToDescription()) ? true : false;
            return (verificationFlag, errorText);
        }
        #endregion
        #region 라이선스 파일 생성/업로드
        // 라이선스 입력 창 load
        private static bool addLicenseFile()
        {
            bool isActive = false;

            // 라이선스 등록 Form
            LicenseInputForm licenseForm = new LicenseInputForm();
            System.Windows.Forms.DialogResult dr = licenseForm.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                AuthenticationType type = licenseForm.authMethod;
                if (type == AuthenticationType.Online)
                {
                    _authMethod = "online";
                    isActive = verificationLicenseOnline(licenseForm.licenseKey);
                }
                if (type == AuthenticationType.Offline)
                {
                    _authMethod = "offline";
                    isActive = verificationLicenseOffline(licenseForm.licenseFilePath);
                }
            }

            return isActive;
        }

        // 암호화 인증파일 생성
        private static bool saveEncryptLicense(LicenseFileStruct newLicenseInfo)
        {
            // 생성 전 PostgreSQL DB 반영
            LicenseUpdateStruct updateLicense = new LicenseUpdateStruct() { lic_key = newLicenseInfo.lic_key, pc_key = newLicenseInfo.pc_key };
            if (LicenseModel.setAPIPCKeyUpdate(updateLicense) == false)
                return false;

            // 라이선스 암호화 파일 생성
            return LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, newLicenseInfo, LicenseStatus.Valid.ToDescription());
        }

        // 라이선스 인증 해제
        private static bool deactiveLicenseOnline(LicenseFileStruct licenseInfo)
        {
            // 네트워크 연결 확인
            if (NetworkHelper.isNetworkConnection() == false || NetworkHelper.isNetworkAvailable() == false)
            {
                _errorText += "Please check your network connection" + Environment.NewLine; // 네트워크 연결을 확인하세요
                return false;
            }

            // API 연결 확인
            if (LicenseModel.isAPIConnection() == false)
            {
                _errorText += "There is a problem with the license verification server. Please contact the administrator." + Environment.NewLine; // 라이선스 조회 서버에 문제가 있습니다 관리자에게 문의하세요
                return false;
            }

            // DB에서 정보 호출
            LicenseFileStruct apiLicense = LicenseModel.getAPILicense(licenseInfo.lic_key);

            // 서버에서 초기화
            LicenseUpdateStruct updateLicense = new LicenseUpdateStruct() { lic_key = apiLicense.lic_key, pc_key = null };
            return LicenseModel.setAPIPCKeyUpdate(updateLicense);
        }

        // 온라인 검증, 라이선스 파일 생성
        private static bool verificationLicenseOnline(string key)
        {
            // 네트워크 연결 확인
            if (NetworkHelper.isNetworkConnection() == false || NetworkHelper.isNetworkAvailable() == false)
            {
                _errorText += "Please check your network connection" + Environment.NewLine; // 네트워크 연결을 확인하세요
                return false;
            }

            // API 연결 확인
            if (LicenseModel.isAPIConnection() == false)
            {
                _errorText += "There is a problem with the license verification server. Please contact the administrator." + Environment.NewLine; // 라이선스 조회 서버에 문제가 있습니다 관리자에게 문의하세요
                return false;
            }

            // API 정보 호출
            LicenseFileStruct apiLicense = LicenseModel.getAPILicense(key);

            // 라이선스 정보 조회
            if (string.IsNullOrEmpty(apiLicense.lic_key) == true)
            {
                _errorText += "You have entered an invalid license key" + Environment.NewLine; // 잘못된 라이선스 키를 입력하였습니다
                return false;
            }

            // PC 고유번호 일치 확인
            if (string.IsNullOrEmpty(apiLicense.pc_key) == false)
            {
                if (apiLicense.pc_key.Equals(getPCKey()) == false)
                {
                    _errorText += "This license is already registered" + Environment.NewLine; // 이미 등록된 라이선스입니다
                    return false;
                }
            }

            // 현재 고유번호 등록
            apiLicense.pc_key = getPCKey();

            // 복사 진행여부: 신규정보의 마지막접속일(현재시간)이 기존정보의 마지막접속일보다 늦어야 작성 진행함
            LicenseFileStruct sysLicenseInfo = LicenseFileHelper.LoadLicenseExecute(GlobalVariable.LICENSE_PATH);
            if (DateTime.Now < sysLicenseInfo.last_updt_dt)
            {
                // Blocked 상태에서 라이선스 발급일보다 더 늦게 접속했다면 접속 불가: 새로운 라이선스 발급 후 접속하세요
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Blocked.ToDescription()))
                {
                    // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                    _errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                    return false;
                }
            }

            // 라이선스 파일 생성
            saveEncryptLicense(apiLicense);

            return true;
        }

        // 오프라인 검증, 라이선스 파일 업로드
        private static bool verificationLicenseOffline(string newLicenseFilePath)
        {
            // 대상 디렉토리가 존재하지 않으면 생성합니다.
            if (!Directory.Exists(GlobalVariable.LICENSE_DIR))
                Directory.CreateDirectory(GlobalVariable.LICENSE_DIR);

            // 복사 진행여부: 신규정보의 마지막접속일이 기존정보의 마지막접속일보다 늦어야 작성 진행함
            LicenseFileStruct newLicenseInfo = LicenseFileHelper.LoadLicenseExecute(newLicenseFilePath);
            LicenseFileStruct sysLicenseInfo = LicenseFileHelper.LoadLicenseExecute(GlobalVariable.LICENSE_PATH);

            /*
            if (newLicenseInfo.last_updt_dt < sysLicenseInfo.last_updt_dt)
            {
                // 라이센스가 이미 만료되어 파일을 인증할 수 없습니다.
                _errorText += "The license has already expired and the file cannot be authenticated." + Environment.NewLine;
                return false;
            }*/
            /*
            if (newLicenseInfo.last_updt_dt < sysLicenseInfo.last_updt_dt)
            {
                // Blocked 상태에서 라이선스 발급일보다 더 늦게 접속했다면 접속 불가: 새로운 라이선스 발급 후 접속하세요
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Blocked.ToDescription()))
                {
                    // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                    _errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                    return false;
                }

                // 재발급인 경우 기존 파일의 마지막접속일 적용
                newLicenseInfo.last_updt_dt = sysLicenseInfo.last_updt_dt;
            }*/

            // 파일 검증
            LicenseFileStruct newLicenseFile = LicenseFileHelper.LoadLicenseFile(newLicenseFilePath);
            LicenseFileStruct sysLicenseFile = LicenseFileHelper.LoadLicenseFile(GlobalVariable.LICENSE_PATH);
            if (newLicenseFile.last_updt_dt <= sysLicenseFile.last_updt_dt)
            {
                // Blocked 상태에서 라이선스 발급일보다 더 늦게 접속했다면 접속 불가: 새로운 라이선스 발급 후 접속하세요
                if (sysLicenseInfo.lic_status.Equals(LicenseStatus.Blocked.ToDescription()))
                {
                    // 시스템 날짜 변경이 감지되어 Blocked 처리 되었습니다. 시스템 날짜를 올바로 설정한 뒤 새로운 라이선스를 발급 후 실행하세요
                    _errorText += "System date modification has been detected, and the license has been Blocked. Please set the system date correctly, request a new license, and proceed." + Environment.NewLine;
                    return false;
                }

                // 라이선스 해제 후 재 인증 차단
                // 이 라이선스는 만료되었습니다. 새로운 라이선스를 발급 후 실행하세요.
                _errorText += "This license has expired. Please issue a new license and run it." + Environment.NewLine;
                return false;
            }

            // 업로드 된 파일 저장
            //if (string.IsNullOrEmpty(newLicenseFilePath) == false)
            //    System.IO.File.Copy(newLicenseFilePath, GlobalVariable.LICENSE_PATH, true);

            // 신규 라이선스 파일 저장
            LicenseFileHelper.CreateLicenseFile(GlobalVariable.LICENSE_PATH, newLicenseInfo);

            return true;
        }
        #endregion
    }

    static class LicenseModel
    {
        public static bool isAPIConnection()
        {
            try
            {
                HttpResponseMessage response = client.GetAsync(KSPOTHelper.License.Variable.WEBAPI_BASE_URL).Result;
                response.EnsureSuccessStatusCode();
                Console.WriteLine("Connection successful.");
                return true;
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
                return false;
            }
            catch (AggregateException ae)
            {
                foreach (var e in ae.InnerExceptions)
                {
                    Console.WriteLine($"Unexpected error: {e.Message}");
                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
                return false;
            }
        }

        private static readonly HttpClient client = new HttpClient();
        private static string getAPIToken(string username, string password)
        {
            try
            {
                var loginUrl = $"{KSPOTHelper.License.Variable.WEBAPI_BASE_URL}/api/login";
                var credentials = new { Username = username, Password = password };
                var content = new StringContent(JsonConvert.SerializeObject(credentials), Encoding.UTF8, "application/json");

                var response = client.PostAsync(loginUrl, content).Result;
                response.EnsureSuccessStatusCode();

                var responseBody = response.Content.ReadAsStringAsync().Result;
                dynamic result = JsonConvert.DeserializeObject(responseBody);
                return result.Token; // JWT 토큰을 반환합니다
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
                return null;
            }
        }

        public static LicenseFileStruct getAPILicense(string key)
        {
            LicenseFileStruct structs = new LicenseFileStruct();

            try
            {
                string apiUrl = $"{KSPOTHelper.License.Variable.WEBAPI_LICENSE_URL}/{key}";

                // token 발급
                string token = getAPIToken(KSPOTHelper.License.Variable.WEBAPI_ID, KSPOTHelper.License.Variable.WEBAPI_PW);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                HttpResponseMessage response = client.GetAsync(apiUrl).Result;
                response.EnsureSuccessStatusCode();
                string responseBody = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine($"GET Response: {responseBody}");

                // JSON 응답을 LicenseFileStruct 객체로 변환
                structs = JsonConvert.DeserializeObject<LicenseFileStruct>(responseBody);
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
            }

            return structs;
        }

        public static bool setAPIPCKeyUpdate(LicenseUpdateStruct structs)
        {
            try
            {
                string apiUrl = $"{KSPOTHelper.License.Variable.WEBAPI_LICENSE_URL}/{structs.lic_key}";

                // token 발급
                string token = getAPIToken(KSPOTHelper.License.Variable.WEBAPI_ID, KSPOTHelper.License.Variable.WEBAPI_PW);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                // 객체를 Json 문자열로 직렬화
                string json = JsonConvert.SerializeObject(structs);

                // Json 문자열을 HttpContent로 변환
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // Put 요청 전송
                HttpResponseMessage response = client.PutAsync(apiUrl, content).Result;

                // 응답 상태 코드 확인
                response.EnsureSuccessStatusCode();

                return true;
            }
            catch (HttpRequestException e)
            {
                XtraMessageBox.Show($"{e.Message}", "Error");
                return false;
            }
        }

        public static string getLicenseTypeName(LicenseType type)
        {
            if (type.Equals(LicenseType.Perpetual) == true)
                return "Perpetual License";
            if (type.Equals(LicenseType.Subscription) == true)
                return "Subscription License";
            if (type.Equals(LicenseType.Lite) == true)
                return "Lite Version";
            if (type.Equals(LicenseType.Trial) == true)
                return "Trial Version";
            return string.Empty;
        }

        public static string getLicenseTypeName(LicenseFileStruct licenseInfo)
        {
            // 영구 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Perpetual.ToDescription()))
                return "Perpetual License";
            // 구독 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Subscription.ToDescription()))
                return "Subscription License";
            // 교육용 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Lite.ToDescription()))
                return "Lite Version";
            // 평가판 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Trial.ToDescription()))
                return "Trial Version";
            return string.Empty;
        }

        public static void SystemLicenseType(LicenseFileStruct licenseInfo)
        {
            // 영구 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Perpetual.ToDescription()))
                GlobalVariable.licenseType = LicenseType.Perpetual;
            // 구독 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Subscription.ToDescription()))
                GlobalVariable.licenseType = LicenseType.Subscription;
            // 교육용 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Lite.ToDescription()))
                GlobalVariable.licenseType = LicenseType.Lite;
            // 평가판 라이선스
            if (licenseInfo.lic_type_cm.Equals(LicenseType.Trial.ToDescription()))
                GlobalVariable.licenseType = LicenseType.Trial;
        }
    }
}
