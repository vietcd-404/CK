using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class NhanVienController : ApiController
    {
        QLSVEntities dt = new QLSVEntities();

        [HttpGet]
        public List<NhanVien> GetNhanViensAll()
        {
            return dt.NhanViens.ToList();
        }

        public IHttpActionResult Post(NhanVien nhanVien)
        {
            if (GetNhanViensAll().Any(y => y.MaNV == nhanVien.MaNV)) {
                return BadRequest();
            }
            dt.NhanViens.Add(nhanVien);
            dt.SaveChanges();
            return Ok();
        }

        public IHttpActionResult Put(NhanVien nhanVien)
        {
            NhanVien nv = dt.NhanViens.FirstOrDefault(z => z.MaNV == nhanVien.MaNV);
            if (nv == null) {
                return NotFound();
            }

            nv.HoTen = nhanVien.HoTen;
            nv.TrinhDo = nhanVien.TrinhDo;
            nv.Luong = nhanVien.Luong;
            dt.SaveChanges();
            return Ok();
        }

        public IHttpActionResult Delete(string ma) {
            NhanVien nv = dt.NhanViens.FirstOrDefault(z => z.MaNV == ma);
            if (nv == null)
            {
                return NotFound();
            }
            dt.NhanViens.Remove(nv);
            dt.SaveChanges();
            return Ok();
        }

        public NhanVien GetSearch(String ma)
        {
            return dt.NhanViens.FirstOrDefault(x => x.MaNV == ma);
        }
    }
}
