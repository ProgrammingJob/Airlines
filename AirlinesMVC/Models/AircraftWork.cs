using System.ComponentModel.DataAnnotations;

namespace AirlinesMVC.Models
{
    public class AircraftWork
    {
        [Display(Name = "Work Order Number")]
        public string WoNumber { get; set; } = string.Empty;

        [Display(Name = "Scheduled Start")]
        [DataType(DataType.DateTime)]
        public DateTime? SchedStartDateTime { get; set; }

        [Display(Name = "Scheduled End")]
        [DataType(DataType.DateTime)]
        public DateTime? SchedEndDateTime { get; set; }

        [Display(Name = "Location")]
        public string LocationCode { get; set; } = string.Empty;

        [Display(Name = "Task Code")]
        public string TaskCode { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Earliest Start")]
        [DataType(DataType.DateTime)]
        public DateTime? EarliestStart { get; set; }

        [Display(Name = "Competency")]
        public string CompetencyId { get; set; } = string.Empty;

        [Display(Name = "Labor per Skill")]
        public int CfLbrperskill { get; set; }

        public string KeyRef { get; set; } = string.Empty;
        public string QueryKey { get; set; } = string.Empty;
        public string LuName { get; set; } = string.Empty;
    }

    public class AircraftWorkResponse
    {
        public string ODataContext { get; set; } = string.Empty;
        public List<AircraftWork> Value { get; set; } = new List<AircraftWork>();
    }
}