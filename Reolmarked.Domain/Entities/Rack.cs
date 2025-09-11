using Reolmarked.Domain.Enumerations;

namespace Reolmarked.Domain.Entities
{
    public class Rack
    {
        public int RackNumber { get; set; }
        public RackStatus RackStatus { get; set; }
        public RackType RackType { get; set; }

        public Rack(int rackNumber, RackStatus rackStatus, RackType rackType)
        {
            RackNumber = rackNumber;
            RackStatus = rackStatus;
            RackType = rackType;
        }
    }
}
