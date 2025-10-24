using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software2ProjectNew
{
    public class AppointmentListItem
    {
       public int AppointmentId {  get; set; }
       public string Name {  get; set; }
       public string Location {  get; set; }
       public DateTime Start {  get; set; }
       public DateTime End {  get; set; }

    }
}
