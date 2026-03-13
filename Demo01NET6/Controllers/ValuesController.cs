using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Demo01NET6.Controllers
{
    [Route("abc/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() {

            return Ok(10);
        }

        /// <summary>
        /// Tinh binh phuong so nguyen nhan vao.
        /// </summary>
        /// <returns>ket qua tinh binh phuong.</returns>
        // GET: api/Employee
        [HttpPost("/BinhPhuong")]
        public IActionResult TinhBinhPhuong(int x)
        {

            return Ok(x*x);
        }


        [HttpPost("/ThongTinXe")]
        public IActionResult ThongTinXe(XeHoi x)
        {
            return Ok(x);
        }
    }


    public class XeHoi
    {
        [Key]
        public int MaXe {  get; set; }
        public string TenXe {  get; set; }
    }
}
