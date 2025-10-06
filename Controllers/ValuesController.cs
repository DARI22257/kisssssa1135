using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace kisssssa1135.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        //1
        // http://localhost:5167/api/Values/Summ?k=2
        //[HttpPost ("Summ")]
        //public ActionResult<Data> Summ(int k, [FromBody] int[] ints)
        //{
        //    if (ints.Length == 0)
        //        return BadRequest("Пользователь дебил");

        //    return Ok(new Data { Result = ints.Where(s => s % k == 0).Sum() });
        //}
        //2


        [HttpPost ("First")]
        public ActionResult<Data> First( [FromBody] int[] ints)
        {
            if (ints.Length == 0)
                return BadRequest("Пользователь дебил");
            for (int i = 0; i < ints.Length; i++)
            {
                if (ints[i ]> 0) return Ok("Раньше встречается положительное число");
                if (ints[i] < 0) return Ok("Раньше встречается отрицательное число");
            }
            return Ok("Нет положительных и отрицательных");
        }


    }
}
