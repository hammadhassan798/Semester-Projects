using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MidtermProject
{
    internal class EventResBL
    {
        public int ID {  get; set; }
        public int event_id { get; set; }
        public int participant_id { get; set; }
        public int team_id { get; set; }
        public int position { get; set; }
        public float score { get; set; }
        public string remarks { get; set; }
        public EventResBL(int ID, int event_id, int participant_id, int team_id, int position, float amount, string remarks)
        {
            this.ID = ID;
            this.event_id = event_id;
            this.participant_id = participant_id;
            this.team_id = team_id;
            this.position = position;
            this.score = amount;
            this.remarks = remarks;
        }
    }
}