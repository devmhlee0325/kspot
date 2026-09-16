using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Helpers
{
    public class SendMail
    {
        public struct SendEmailInfo
        {
            public string SmtpPath { get; set; }
            public int SmtpPort { get; set; }

            public string LoginEmailID { get; set; }
            public string LoginEmailPW { get; set; }

            /// <summary>발신자</summary>
            public EmailIdentity Sender { get; set; }
            /// <summary>수신자</summary>
            public List<EmailIdentity> ToRecipients { get; set; }
            /// <summary>참조자</summary>
            public List<EmailIdentity> CCRecipients { get; set; }
            /// <summary>숨은 참조자</summary>
            public List<EmailIdentity> BccRecipients { get; set; }
        }
        public struct EmailIdentity
        {
            public string EmailAddress { get; set; }
            public string DisplayName { get; set; }
        }

        public struct EmailContents
        {
            public string Subject { get; set; }
            public string Body { get; set; }
            public bool isBodyHtml { get; set; }
            public string[] AttachmentPath { get; set; }
        }

        public (bool, string) Send(SendEmailInfo mailInfo, EmailContents mailContents)
        {
            // 예외처리: 구조체에 필수사항 확인
            if (mailInfo.SmtpPath.Trim().Length == 0) { return (false, "SMTP 주소를 입력하세요"); }
            if (mailInfo.SmtpPort < 0) { return (false, "SMTP 포트번호를 입력하세요"); }
            if (mailInfo.LoginEmailID.Trim().Length == 0) { return (false, "로그인 ID를 입력하세요"); }
            if (mailInfo.LoginEmailPW.Trim().Length == 0) { return (false, "로그인 비밀번호를 입력하세요"); }
            if (mailInfo.Sender.EmailAddress.Trim().Length == 0) { return (false, "보내는사람 주소를 입력하세요"); }
            if (mailInfo.ToRecipients.Count == 0) { return (false, "받는사람 주소를 1개 이상 입력하세요"); }
            if (mailContents.Subject.Trim().Length == 0) { return (false, "메일 제목을 입력하세요"); }

            bool isSend = false;
            string errMessage = string.Empty;

            // 이메일 전송 처리
            try
            {
                // SMTP 구성
                SmtpClient smtpClient = new SmtpClient(mailInfo.SmtpPath, mailInfo.SmtpPort);

                // SMTP 보안 연결 설정
                //smtpClient.EnableSsl = true; // TLS/SSL 활성화
                smtpClient.UseDefaultCredentials = false;

                // 계정 인증 정보
                NetworkCredential basicAuthenticationInfo = new NetworkCredential(mailInfo.LoginEmailID, mailInfo.LoginEmailPW);
                smtpClient.Credentials = basicAuthenticationInfo;

                // 이메일 설정
                MailMessage mailMsg = new MailMessage();

                // 이메일 전송 설정: 보내는사람
                mailMsg.From = new MailAddress(mailInfo.Sender.EmailAddress, mailInfo.Sender.DisplayName);

                // 이메일 전송 설정: 받는사람
                if (mailInfo.ToRecipients != null)
                {
                    foreach (var item in mailInfo.ToRecipients)
                    {
                        mailMsg.To.Add(new MailAddress(item.EmailAddress, item.DisplayName));
                    }
                }

                // 이메일 전송 설정: 참조
                if (mailInfo.CCRecipients != null)
                {
                    foreach (var item in mailInfo.CCRecipients)
                    {
                        mailMsg.CC.Add(new MailAddress(item.EmailAddress, item.DisplayName));
                    }
                }

                // 이메일 전송 설정: 숨은참조
                if (mailInfo.BccRecipients != null)
                {
                    foreach (var item in mailInfo.BccRecipients)
                    {
                        mailMsg.Bcc.Add(new MailAddress(item.EmailAddress, item.DisplayName));
                    }
                }

                // 메일 내용
                mailMsg.Subject = mailContents.Subject;
                mailMsg.Body = mailContents.Body;
                mailMsg.IsBodyHtml = mailContents.isBodyHtml;
                mailMsg.SubjectEncoding = Encoding.UTF8;
                mailMsg.BodyEncoding = Encoding.UTF8;

                // 첨부파일 포함
                if (mailContents.AttachmentPath != null)
                {
                    foreach (var item in mailContents.AttachmentPath)
                    {
                        if (string.IsNullOrEmpty(item) == true)
                            continue;
                        mailMsg.Attachments.Add(new Attachment(item));
                    }
                }

                // 메일 전송
                smtpClient.Send(mailMsg);
                isSend = true;
            }
            catch (SmtpException ex) { errMessage = "SmtpException\n" + ex.Message; }
            catch (Exception ex) { errMessage = ex.Message; }

            return (isSend, errMessage);
        }
    }
}
