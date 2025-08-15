using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA1N2
{
    public class phienLV
    {
        //Các thông tin người dùng và thông tin duy trì cấp code, có set duy trì trong cấp hệ thống của dự án
        public static string CodeUser { get; set; }
        public static string PassUser { get; set; }
        public static string TypeUser { get; set; }
        public static string RMBType { get; set; }
        public static string RMBCode { get; set; }
        public static string RMBPass { get; set; }

        public static List<string> DanhSachLopDanhNghia { get; set; } = new List<string>();
        public static List<string> DanhSachLopHocPhan { get; set; } = new List<string>();

        public static string ConnectionString { get; set; } = "Server=TUGEND-FAKAS\\TGFSQLSERVER;Database=DoAn1_QLSV;Integrated Security = True;";
        //public static string ConnectionString { get; set; } = "Server=AnhQuan\\SQLEXPRESS01;Database=DoAn1_QLSV;Trusted_Connection=True;";
        public static bool IsLogoutRequested { get; set; } = false;

        public static void Clear()
        {
            CodeUser = null;
            PassUser = null;
            TypeUser = null;
            RMBCode = null;
            RMBPass = null;
            IsLogoutRequested = false;
            DanhSachLopDanhNghia.Clear();
            DanhSachLopHocPhan.Clear();
        }
    }
}
