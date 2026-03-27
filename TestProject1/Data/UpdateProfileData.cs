using NUnit.Framework;
using System.Collections;

namespace SeleniumProject.TestData
{
    public class UpdateProfileData
    {
        public static IEnumerable TestCases
        {
            get
            {
                // TestCaseData(testcaseId, fullName, phone, expectedResult)
                yield return new TestCaseData(
                    "SuaThongTin_01",
                    "Trúc Linh Updated",
                    "0987678877",
                    "Cập nhật thông tin thành công"
                );
                yield return new TestCaseData(
                    "SuaThongTin_04",
                    "Trúc Linh",
                    "abcxyz",
                    "Hiển thị lỗi số điện thoại không hợp lệ"
                );
            }
        }
    }
}