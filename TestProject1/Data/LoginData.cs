using NUnit.Framework;
using System.Collections;

namespace SeleniumProject.TestData
{
    public class LoginData
    {
        public static IEnumerable TestCases
        {
            get
            {
                // TestCaseData(testcaseId, email, password, expectedResult)
                yield return new TestCaseData(
                    "DangNhap_01",
                    "linhb@gmail.com",
                    "111111",
                    "Đăng nhập thành công"
                );
                yield return new TestCaseData(
                    "DangNhap_02",
                    "emailkhongtontai@gmail.com",
                    "111111",
                    "Tài khoản không tồn tại. Vui lòng kiểm tra lại."
                );
                yield return new TestCaseData(
                    "DangNhap_13",
                    "linhb@gmail.com",
                    "samatkhau",
                    "Khóa tài khoản"
                );
            }
        }
    }
}