using System;
using System.Collections.Generic;
using System.Text;

namespace Billiardsclubmanagement.DTO
{
    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }
        public DateTime? GioBatDauHienTai { get; set; }
    }
}
