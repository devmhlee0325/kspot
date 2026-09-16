using DevExpress.XtraEditors;
using KSPOT_LICENSE.Helpers.Database;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Presenters
{
    class EmailPresenter
    {
        private readonly IEmailView _view;

        public EmailPresenter(IEmailView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            SenderSet();
            ReceiverItemSet();
        }
        private void SenderSet()
        {
            if(GlobalVariable.userId != null && GlobalVariable.userId != "")
            {
                DataTable dt = EmailModel.senderInfo();
                if(dt != null && dt.Rows.Count > 0)
                {
                    _view.tbSender.Text = dt.Rows[0]["EMAIL"].ToString();//$"{dt.Rows[0]["USER_NM"]}({dt.Rows[0]["EMAIL"]})";
                }
            }
        }
        //private void ReceiverItemSet()
        //{
        //    if (_view.prodNums != null)
        //    {
        //        var instance = PostgreSQLSingleton.Instance;

        //        string sql = " SELECT U.USER_ID, (U.USER_NM || '(' || U.EMAIL || ')') AS EMAIL FROM LICENSE L "
        //            + " LEFT OUTER JOIN USER_MASTER U ON L.CUST_ID = U.USER_ID WHERE ";

        //        for (int cnt = 0; cnt < _view.prodNums.Length; cnt++)
        //        {
        //            sql += $" L.LIC_KEY = '{_view.prodNums[cnt]}' ";
        //            if (cnt != _view.prodNums.Length - 1)
        //                sql += " OR ";
        //        }
        //        sql += " GROUP BY U.USER_ID, U.USER_NM, U.EMAIL ";
        //        DataTable dt = (DataTable)instance.LoadQueryTable(sql);

        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            _view.tkReceiver.Properties.BeginUpdate();
        //            for (int row = 0; row < dt.Rows.Count; row++)
        //            {
        //                _view.tkReceiver.Properties.Tokens.AddToken(dt.Rows[row]["EMAIL"].ToString(), dt.Rows[row]["USER_ID"].ToString());
        //                _view.tkReceiver.SelectItem(dt.Rows[row]["USER_ID"].ToString());

        //            }
        //            _view.tkReceiver.Properties.EndUpdate();
        //        }

        //    }
        //}
        private void ReceiverItemSet()
        {
            if(_view.prodNums != null)
            {
                DataTable dt = EmailModel.receiverInfo(_view.prodNums);
                if(dt != null && dt.Rows.Count > 0)
                {
                    _view.tkReceiver.Properties.BeginUpdate();
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {                        
                        _view.tkReceiver.Properties.Tokens.AddToken(dt.Rows[row]["email"].ToString(), dt.Rows[row]["cust_nm"].ToString());
                        _view.tkReceiver.SelectItem(dt.Rows[row]["cust_nm"].ToString());
                        
                    }
                    _view.tkReceiver.Properties.EndUpdate();
                }

            }
        }

        private void WireViewEvents()
        {
            _view.SendEmailEvent += _view_SendEmailEvent;
        }

        private void _view_SendEmailEvent(object sender, EventArgs e)
        {
            /*
            try
            {
                //SmtpClient mySmtpClient = new SmtpClient("smtp.gmail.com", 587);
                SmtpClient mySmtpClient = new SmtpClient("mail.cheminet.kr", 587);

                // SMTP 보안 연결 설정
                //mySmtpClient.EnableSsl = true; // TLS/SSL 활성화
                mySmtpClient.UseDefaultCredentials = false;

                // Gmail 계정 인증 정보
                //System.Net.NetworkCredential basicAuthenticationInfo = new System.Net.NetworkCredential("cheminet2000@gmail.com", "jree jasy ccdz ckvx");
                System.Net.NetworkCredential basicAuthenticationInfo = new System.Net.NetworkCredential("cheminet@cheminet.kr", "!1badabada");
                mySmtpClient.Credentials = basicAuthenticationInfo;

                // 보내는 사람 및 받는 사람 설정
                MailAddress from = new MailAddress("cheminet@cheminet.kr", "켐아이넷(주)");
                MailAddress to = new MailAddress("mhlee@cheminet.kr", "무대리");
                
                MailMessage myMail = new MailMessage();
                myMail.From = from;

                for (int cnt = 0; cnt < _view.tkReceiver.SelectedItems.Count; cnt++)
                {
                    string[] name = _view.tkReceiver.SelectedItems[cnt].Description.Split('(');
                    name[1] = name[1].Replace(")", "");
                    myMail.To.Add(new MailAddress(name[1], name[0]));//받는사람
                }

                //myMail.To.Add(new MailAddress("mhlee@cheminet.kr", "이무호 대리"));//받는사람
                //myMail.To.Add(new MailAddress("jslee@cheminet.kr", "이지성 연구원"));//받는사람

                //myMail.To.Add(new MailAddress("", ""));//받는사람
                //myMail.CC.Add(new MailAddress("", ""));//참조

                myMail.Bcc.Add(new MailAddress("cheminet@cheminet.kr", "켐아이넷(주)"));//숨은참조
 

                // 답장 주소 설정
                //MailAddress replyTo = new MailAddress("jslee@cheminet.kr");
                //myMail.ReplyToList.Add(replyTo);

                ////파일 첨부
                //Attachment attachment = new Attachment(@"E:\CODE\KSPOT\Installer\K-SPOT-SetupFiles\K-SPOT.exe");
                //myMail.Attachments.Add(attachment);                

                // 메일 제목 및 본문 설정
                myMail.Subject = _view.tbTitle.Text;
                //myMail.Body = "<b>Test Mail</b><br>using <b>HTML</b>.";
                myMail.Body = _view.htmlContent.HtmlTemplate.Template;
                myMail.IsBodyHtml = true;

                myMail.SubjectEncoding = System.Text.Encoding.UTF8;
                myMail.BodyEncoding = System.Text.Encoding.UTF8;

                // 메일 전송
                mySmtpClient.Send(myMail);

                XtraMessageBox.Show("메일 전송이 완료되었습니다.","[안 내]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SmtpException ex)
            {
                throw new ApplicationException("SmtpException has occurred: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }*/

            // 받는사람 정리
            List<Helpers.SendMail.EmailIdentity> toRecipients = new List<Helpers.SendMail.EmailIdentity>();
            for (int cnt = 0; cnt < _view.tkReceiver.SelectedItems.Count; cnt++)
            {
                string[] name = _view.tkReceiver.SelectedItems[cnt].Description.Split('(');
                name[1] = name[1].Replace(")", "");
                toRecipients.Add(new Helpers.SendMail.EmailIdentity { EmailAddress = name[1], DisplayName = name[0] });
            }


            // 메일 전송 준비
            Helpers.SendMail.SendEmailInfo mailInfo = new Helpers.SendMail.SendEmailInfo()
            {
                SmtpPath = "mail.cheminet.kr",
                SmtpPort = 587,
                LoginEmailID = "cheminet@cheminet.kr",
                LoginEmailPW = "!1badabada",
                Sender = new Helpers.SendMail.EmailIdentity { EmailAddress = "cheminet@cheminet.kr", DisplayName = "켐아이넷(주)" },
                ToRecipients = toRecipients,
                CCRecipients = null,
                BccRecipients = new List<Helpers.SendMail.EmailIdentity> { new Helpers.SendMail.EmailIdentity { EmailAddress = "cheminet@cheminet.kr", DisplayName = "켐아이넷(주)" } }
            };

            // 메일 내용 준비
            Helpers.SendMail.EmailContents mailContents = new Helpers.SendMail.EmailContents()
            {
                Subject = _view.tbTitle.Text,
                Body = _view.htmlContent.HtmlTemplate.Template,
                isBodyHtml = true,
                AttachmentPath = null
            };

            // 메일 전송
            Helpers.SendMail sendMail = new Helpers.SendMail();
            (bool, string) item = sendMail.Send(mailInfo, mailContents);

            if (item.Item1 == true)
                MessageBox.Show($"이메일 전송 성공 {item.Item2}");
            else
                MessageBox.Show($"이메일 전송 실패 {item.Item2}");
        }    
    }
}
