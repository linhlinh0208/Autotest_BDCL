using NUnit.Framework;
using System.Collections;

namespace SeleniumProject.TestData
{
    public class RegisterData
    {
        public static IEnumerable TestCases
        {
            get
            {
                // TestCaseData(testcaseId, fullName, email, phone, password, confirmPassword, expectedResult)
                yield return new TestCaseData(
                    "DangKy_01",
                    "Trúc Linh",
                    "linhb@gmail.com",
                    "0987678876",
                    "111111",
                    "111111",
                    "Đăng ký tài khoản thành công"
                );
                yield return new TestCaseData(
                    "DangKy_03",
                    "",
                    "linhb@gmail.com",
                    "0987678876",
                    "111111",
                    "111111",
                    "Hiển thị báo lỗi ở tên đăng nhập"
                );
                yield return new TestCaseData(
                    "DangKy_26",
                    "Nguyen Van A",
                    "linhb@gmail.com",
                    "0987678876",
                    "111111",
                    "111111",
                    "Thông báo Email đã tồn tại"
                );
            }
        }
    }
}