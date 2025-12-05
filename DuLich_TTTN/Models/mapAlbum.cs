using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DuLich_TTTN.Models
{
    public class mapAlbum
    {
        public AlbumAnh ChiTiet(int id)
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.AlbumAnhs.Find(id);
        }
        public List<AlbumAnh> DanhSach()
        {
            DuLichTTTNEntities db = new DuLichTTTNEntities();
            return db.AlbumAnhs.ToList();
        }
       
    }
}