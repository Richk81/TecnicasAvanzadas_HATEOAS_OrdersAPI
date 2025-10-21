namespace HATEOAS_OrdersAPI.Models
{
    // DTO (Data Transfer Object) principal
    public class OrderDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; } // Pending, Paid, Cancelled
        public decimal TotalAmount { get; set; }

        // Lista de enlaces HATEOAS
        public List<LinkDto> Links { get; set; } = new List<LinkDto>();
    }

    // Clase auxiliar para los enlaces
    public class LinkDto
    {
        public string Href { get; set; }
        public string Rel { get; set; }
        public string Method { get; set; }

        public LinkDto(string href, string rel, string method)
        {
            Href = href;
            Rel = rel;
            Method = method;
        }
    }
}

