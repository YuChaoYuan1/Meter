using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LYTest.CtrlCmd.WuHan
{
    /// <summary>
    /// 开始试验
    /// </summary>
    internal class StartTaskMessage
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public string TaskId { get; set; }

        /// <summary>
        /// 试验方式,0:全自动,1:半自动（只做当前试验项，做完当前试验项后自动结束，跟上位机软件中单步检测一样）
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 试验项名称,如果type为1时，item必传
        /// </summary>
        public string Item { get; set; }


    }


    internal class EndTaskMessage
    {
        public string TaskId { get; set; }
    }
}
