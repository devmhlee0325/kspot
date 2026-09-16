using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Reflection;
using System.Xml.Linq;
using Microsoft.Win32;

namespace KSPOT.Helpers
{
    class RegisterHelper
    {
        public RegisterHelper() { }

        public string loadPackageVersion(string programName)
        {
            string packageVersion = string.Empty;
            RegistryKey key;

            // 제어판 > 프로그램 추가 제거 확인
            string path = @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
            string path64 = @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall";
            key = Registry.CurrentUser.OpenSubKey(path);
            string packageVersion1 = findPackageVersion(key, programName);
            packageVersion = packageVersion1 == string.Empty ? packageVersion : packageVersion1;
            key = Registry.LocalMachine.OpenSubKey(path);
            string packageVersion2 = findPackageVersion(key, programName);
            packageVersion = packageVersion2 == string.Empty ? packageVersion : packageVersion2;
            key = Registry.LocalMachine.OpenSubKey(path64);
            string packageVersion3 = findPackageVersion(key, programName);
            packageVersion = packageVersion3 == string.Empty ? packageVersion : packageVersion3;

            return packageVersion;
        }
        private string findPackageVersion(RegistryKey key, string programName)
        {
            string displayVersion = string.Empty;
            foreach (string keyName in key.GetSubKeyNames())
            {
                RegistryKey subkey = key.OpenSubKey(keyName);
                string displayName = subkey.GetValue("DisplayName") as string;
                if (displayName != null)
                {
                    if (displayName.Equals(programName))
                    {
                        //displayVersion = subkey.GetValue("DisplayVersion") as string;
                        string location = subkey.GetValue("InstallLocation") as string;
                        string nowDirectory = Assembly.GetExecutingAssembly().Location;
                        // 레지스트리와 실행위치가 같을 떄 반환
                        if (nowDirectory.Contains(location))
                            displayVersion = subkey.GetValue("DisplayVersion") as string;
                    }
                }
            }
            return displayVersion;
        }
    }
}
