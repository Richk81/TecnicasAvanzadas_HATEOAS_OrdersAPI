using Microsoft.AspNetCore.Mvc;
using HATEOAS_OrdersAPI.Models;

namespace HATEOAS_OrdersAPI.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        // GET api/orders/{id}
        [HttpGet("{id}", Name = "GetOrder")]
        public ActionResult<OrderDto> GetOrder(int id)
        {
            // Simulación de datos (sin base de datos)
            var order = new OrderDto
            {
                OrderId = id,
                CustomerName = "Juan Pérez",
                Status = id switch
                {
                    1 => "Pending",
                    2 => "Paid",
                    3 => "Cancelled",
                    _ => "Pending"
                },
                TotalAmount = 150.75m
            };

            // Enlace principal (self)
            order.Links.Add(new LinkDto(
                Url.Link("GetOrder", new { id }),
                "self",
                "GET"
            ));

            // Enlace para volver a todas las órdenes
            order.Links.Add(new LinkDto(
                Url.Link("GetAllOrders", new { }),
                "list_all",
                "GET"
            ));

            // Lógica condicional según el estado ---
            switch (order.Status)
            {
                case "Pending":
                    order.Links.Add(new LinkDto(
                        Url.Link("PayOrder", new { id }),
                        "pay",
                        "POST"
                    ));
                    order.Links.Add(new LinkDto(
                        Url.Link("CancelOrder", new { id }),
                        "cancel",
                        "DELETE"
                    ));
                    break;

                case "Paid":
                    order.Links.Add(new LinkDto(
                        Url.Link("TrackShipment", new { id }),
                        "track_shipment",
                        "GET"
                    ));
                    order.Links.Add(new LinkDto(
                        Url.Link("RefundOrder", new { id }),
                        "refund",
                        "POST"
                    ));
                    break;

                case "Cancelled":
                    // Solo muestra self y list_all
                    break;
            }

            return Ok(order);
        }

        // GET api/orders (solo listado general)
        [HttpGet(Name = "GetAllOrders")]
        public ActionResult<IEnumerable<string>> GetAllOrders()
        {
            return Ok(new[] { "Orden 1", "Orden 2", "Orden 3" });
        }

        // Endpoints simulados para los enlaces HATEOAS
        [HttpPost("{id}/pay", Name = "PayOrder")]
        public IActionResult PayOrder(int id) => Ok($"Orden {id} pagada.");

        [HttpDelete("{id}/cancel", Name = "CancelOrder")]
        public IActionResult CancelOrder(int id) => Ok($"Orden {id} cancelada.");

        [HttpGet("{id}/track", Name = "TrackShipment")]
        public IActionResult TrackShipment(int id) => Ok($"Rastreando envío de la orden {id}.");

        [HttpPost("{id}/refund", Name = "RefundOrder")]
        public IActionResult RefundOrder(int id) => Ok($"Reembolso solicitado para la orden {id}.");
    }
}

