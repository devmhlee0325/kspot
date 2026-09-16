using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Helpers
{
    public class TokenManager
    {
        public static void AddToken(TokenEdit tokenEdit, System.Drawing.Point point, string tokenName)
        {
            var tokenEditProperties = tokenEdit.Properties;

            // 기존 토큰 중 series.Name과 같은 토큰이 있는지 확인
            var existingToken = tokenEditProperties.Tokens.FirstOrDefault(token => token.Description.Equals(tokenName));
            tokenEdit.Properties.BeginUpdate();

            // 기존 토큰이 있으면 Value 교체
            if (existingToken != null)
            {
                existingToken.Value = new System.Drawing.Point(point.X, point.Y);
                //_view.tokenValueChangedEvent();
            }
            else
            {
                // 새 토큰 추가 (series.Name, clickCvPoint를 사용하여 토큰 생성)
                tokenEditProperties.Tokens.AddToken(tokenName, point);
                // 새로 추가한 토큰(또는 clickCvPoint)를 선택 처리
                tokenEdit.SelectItem(point);
            }

            tokenEdit.Properties.EndUpdate();
        }
    }
}
