using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LYTest.CtrlCmd.WuHan
{
    internal class TaskParam
    {
        public string TokenId { get; set; }
        public string TokenName { get; set; }
        public string TokenNo { get; set; }
        public string Scheme { get; set; }
        public SampleInformationItem[] SampleInformation { get; set; } = new SampleInformationItem[0];

    }

    internal class SampleInformationItem
    {
        public string Seat { get; set; }
        public string AssetCode { get; set; }
        public string ModelCode { get; set; }
        public string MadeNo { get; set; }
        public string EquipName { get; set; }
        public string AccuracyClass { get; set; }
        public string WaccuracyClass { get; set; }
        public string ActiveConstant { get; set; }
        public string ReactiveConstant { get; set; }
        public string Manufacturer { get; set; }
        public string EquipType { get; set; }
        public string BarCode { get; set; }
        public string VoltCode { get; set; }
        public string RatedCurrent { get; set; }
        public string MadeDate { get; set; }
        public string AccessWay { get; set; }
        public string WiringMode { get; set; }
        public string Frequency { get; set; }
        public string InspectUnit { get; set; }
        public string MetCommProt { get; set; }
        public string MetCommMode { get; set; }
        public string MetBaudRate { get; set; }
        public string MeterAddr { get; set; }

    }
}
