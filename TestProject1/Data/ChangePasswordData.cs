using NUnit.Framework;
using System.Collections;

namespace SeleniumProject.TestData
{
    public class ChangePasswordData
    {
        public static IEnumerable TestCases
        {
            get
            {
                // TestCaseData(testcaseId, email, currentPassword, newPassword, confirmNewPassword, expectedResult)
                yield return new TestCaseData(
                    "DoiMatKhau_01",
                    "linhb@gmail.com",
                    "111111",
                    "222222",
                    "222222",
                    "Đổi mật khẩu thành công"
                );
                yield return new TestCaseData(
                    "DoiMatKhau_11",
                    "linhb@gmail.com",
                    "111111",
                    "  222222",
                    "  222222",
                    "Hệ thống tự trim khoảng trắng và đổi mật khẩu thành công"
                );
            }
        }
    }
}