namespace IncidentAPI_Devops.Models
{
    public class Incident
    {
        public int Id { get; set; }
        public String Title { get; set; } = string.Empty;
        public String Description { get; set; } = string.Empty;
	    public String Severity { get; set; } = string.Empty;
        public String Status { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }

	}
}
