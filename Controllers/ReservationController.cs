using Microsoft.AspNetCore.Mvc;
using WebServices.Models;

namespace WebServices.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ReservationController : ControllerBase
	{
		private IReservationRepository repo = ReservationRepository.getRepository();

		[HttpGet]
		public IEnumerable<Reservation> GetAllReservations()
		{
			return repo.GetAll();
		}

		[HttpGet("{id}")]
		public Reservation GetReservation(int id)
		{
			return repo.Get(id);
		}

		[HttpPost("Create")]
		public Reservation CreateReservation([FromForm] Reservation item)
		{
			return repo.Add(item);
		}

		[HttpPut("Update")]
		public bool UpdateReservation([FromForm] Reservation item)
		{
			return repo.Update(item);
		}

		[HttpDelete("Delete/{id}")]
		public void DeleteReservation(int id)
		{
			repo.Remove(id);
		}
	}
}
