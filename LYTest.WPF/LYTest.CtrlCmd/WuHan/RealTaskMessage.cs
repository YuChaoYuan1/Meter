using System.Collections.Generic;

namespace LYTest.CtrlCmd.WuHan
{
    internal class RealTaskMessage
    {
        public string TaskId { get; set; }
        public string ItemName { get; set; }
        public List<MeterVeriCompConcItem> MeterVeriCompConc { get; set; } = new List<MeterVeriCompConcItem>();

        public List<VBasicerrMeterConcItem> VBasicerrMeterConc { get; set; } = new List<VBasicerrMeterConcItem>();


    }

    internal class MeterVeriCompConcItem
    {
        /// <summary>
        /// 检定任务编号 
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 地区码 
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号 
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        ///条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 外观标志及通电检查试验结论
        /// </summary>
        public string intuitConcCode { get; set; }
        /// <summary>
        /// 基本误差试验结论
        /// </summary>
        public string basicErrorConcCode { get; set; }
        /// <summary>
        /// 电能表常数试验结论
        /// </summary>
        public string constConcCode { get; set; }
        /// <summary>
        /// 潜动试验结论
        /// </summary>
        public string creepingConcCode { get; set; }
        /// <summary>
        /// 日计时误差试验结论
        /// </summary>
        public string dayerrConcCode { get; set; }
        /// <summary>
        /// 功率消耗试验结论
        /// </summary>
        public string powerConcCode { get; set; }
        /// <summary>
        /// 交流电压试验结论
        /// </summary>
        public string voltConcCode { get; set; }
        /// <summary>
        /// 通信规约一致性检查试验结论
        /// </summary>
        public string standardConcCode { get; set; }
        /// <summary>
        /// 载波通信性能试验结论
        /// </summary>
        public string waveConcCode { get; set; }
        /// <summary>
        /// 误差变差试验结论
        /// </summary>
        public string errorConcCode { get; set; }
        /// <summary>
        /// 误差一致性试验结论
        /// </summary>
        public string consistConcCode { get; set; }
        /// <summary>
        /// 负载电流升降变差试验结论
        /// </summary>
        public string variationConcCode { get; set; }
        /// <summary>
        /// 电流过载试验结论
        /// </summary>
        public string overloadConcCode { get; set; }
        /// <summary>
        /// 时段投切误差试验结论 
        /// </summary>
        public string tsConcCode { get; set; }
        /// <summary>
        /// 走字实验误差试验结论 
        /// </summary>
        public string runingConcCode { get; set; }
        /// <summary>
        /// 需量周期误差试验结论 
        /// </summary>
        public string periodConcCode { get; set; }
        /// <summary>
        /// 需量示值误差试验结论
        /// </summary>
        public string valueConcCode { get; set; }
        /// <summary>
        /// 密钥下装试验结论  
        public string keyConcCode { get; set; }
        /// <summary>
        /// 参数设置试验结论        
        /// </summary> 
        public string settingConcCode { get; set; }
        /// <summary>
        /// 安全认证试验结论        
        public string esamConcCodev { get; set; }
        /// <summary>
        /// 费控远程数据回抄试验结论
        /// </summary>
        public string remoteConcCode { get; set; }
        /// <summary>
        /// 费控保电试验结论
        /// </summary>
        public string ehConcCode { get; set; }
        /// <summary>
        /// 费控告警试验结论
        /// </summary>
        public string warnConcCode { get; set; }
        /// <summary>
        /// 剩余电量递减准确度试验结论
        /// </summary>
        public string surplusConcCode { get; set; }
        /// <summary>
        /// 费控取消保电试验结论
        /// </summary>
        public string ecConcCode { get; set; }
        /// <summary>
        /// 费控取消告警试验结论
        /// </summary>
        public string warnCancelConcCode { get; set; }
        /// <summary>
        /// 费控合闸试验结论
        /// </summary>
        public string switchOnConcCode { get; set; }
        /// <summary>
        /// 费控拉闸试验结论
        /// </summary>
        public string switchOutConcCode { get; set; }
        /// <summary>
        /// 电能表清零试验结论
        /// </summary>
        public string resetEqMetConcCode { get; set; }
        /// <summary>
        /// 最大需量清零试验结论
        /// </summary>
        public string resetDemandMetConcCode { get; set; }
        /// <summary>
        /// 广播校时功能试验结论
        /// </summary>
        public string timingMetConcCode { get; set; }
        /// <summary>
        /// 电能表通讯测试试验结论
        /// </summary>
        public string comminicateMetConcCode { get; set; }
        /// <summary>
        /// 探测表地址试验结论
        /// </summary>
        public string addressMetConcCode { get; set; }
        /// <summary>
        /// 多功能口测试试验结论
        /// </summary>
        public string multiInterfaceMetConcCode { get; set; }
        /// <summary>
        /// 闰年切换结论
        /// </summary>
        public string leapYearMetConc
        { get; set; }
        /// <summary>
        /// 任意数据读取试验结论
        /// </summary>
        public string paraReadMetConcCode
        { get; set; }
        /// <summary>
        /// 任意数据写入试验结论
        /// </summary>
        public string paraSetMetConc
        { get; set; }
        /// <summary>
        /// 标准偏差试验结论
        /// </summary>
        public string deviationMetConc
        { get; set; }
        /// <summary>
        /// 红外结论试验结论
        /// </summary>
        public string gpsConc
        { get; set; }
        /// <summary>
        /// 封印处理标志
        /// </summary>
        public string sealHandleFlag
        { get; set; }
        /// <summary>
        /// 封印处理时间
        /// </summary>
        public string sealHandleDate
        { get; set; }
        /// <summary>
        /// 起动试验结论
        /// </summary>
        public string startingConcCode
        { get; set; }
        /// <summary>
        /// 预置参数检查1试验结论
        /// </summary>
        public string presetPara1CheckConcCode
        { get; set; }
        /// <summary>
        /// 电能表485密码修改试验结论
        /// </summary>
        public string passwordChangeConcCode
        { get; set; }
        /// <summary>
        /// 预置参数设置1试验结论
        /// </summary>
        public string presetPara1SetConcCode
        { get; set; }
        /// <summary>
        /// 可靠性验证试验结论
        /// </summary>
        public string reliabilityConcCode
        { get; set; }
        /// <summary>
        /// 稳定性试验结论
        /// </summary>
        public string moveStabilityTestConcCode
        { get; set; }
        /// <summary>
        /// 抗震性能试验结论
        /// </summary>
        public string antiSeismictestConcCode
        { get; set; }
        /// <summary>
        /// 预置参数检查2试验结论
        /// </summary>
        public string presetPara2CheckConcCode
        { get; set; }
        /// <summary>
        /// 预置参数检查3试验结论
        /// </summary>
        public string presetPara3CheckConcCode
        { get; set; }
        /// <summary>
        /// 预置参数设置2试验结论
        /// </summary>
        public string presetPara2SetConcCode
        { get; set; }
        /// <summary>
        /// 预置参数设置3试验结论
        /// </summary>
        public string presetPara3SetConcCode
        { get; set; }
        /// <summary>
        /// 硬件版本
        /// </summary>
        public string hwVer
        { get; set; }
        /// <summary>
        /// 故障原因
        /// </summary>
        public string faultReason
        { get; set; }
        /// <summary>
        /// 电能表电能计量功能试验结论
        /// </summary>
        public string eleEnergyFuncConcCode
        { get; set; }
        /// <summary>
        /// 电能表费率和时段功能试验结论
        /// </summary>
        public string rateTimeFuncConcCode
        { get; set; }
        /// <summary>
        /// 电能表事件记录功能试验结论
        /// </summary>
        public string eventRecFuncConcCode
        { get; set; }
        /// <summary>
        /// 影响量试验结论
        /// </summary>
        public string influenceQtyConcCode
        { get; set; }
        /// <summary>
        /// 测量重复性试验结论
        /// </summary>
        public string meaRepConcCode
        { get; set; }
        /// <summary>
        /// 辅助电源试验结论
        /// </summary>
        public string auxPowConcCode
        { get; set; }
        /// <summary>
        /// 报警功能试验结论
        /// </summary>
        public string alarmFuncConcCode
        { get; set; }
        /// <summary>
        /// 红外通信测试试验结论
        /// </summary>
        public string infraredTestConcCode
        { get; set; }
        /// <summary>
        /// 通电检查试验结论
        public string eleChkConcCode
        { get; set; }
        /// <summary>
        /// 计度器和总电能示值误差结论
        /// </summary>
        public string meterErrorConcCode
        { get; set; }
        /// <summary>
        /// 费率时段电能示值误差试验结论
        /// </summary>
        public string timeErrorConcCode
        { get; set; }
        /// <summary>
        /// 电能表最大需量误差试验结论
        /// </summary>
        public string maxDemandErrorConcCode
        { get; set; }
        /// <summary>
        /// 通讯模块互换能力试验新规结论
        /// </summary>
        public string commModeChgConcCode
        { get; set; }
        /// <summary>
        /// 通讯模块接口带载能力试验结论
        /// </summary>
        public string commModeIntConcCode
        { get; set; }
        /// <summary>
        /// 冻结功能试验结论
        /// </summary>
        public string frozenFuncConcCode
        { get; set; }
        /// <summary>
        /// 电能表时钟示值误差试验结论
        /// </summary>
        public string clockValueConcCode
        { get; set; }
        /// <summary>
        /// 密钥恢复试验结论试验结论
        /// </summary>
        public string keyRecoveryConcCode
        { get; set; }
        /// <summary>
        /// 钱包初始化试验结论试验结论
        /// </summary>
        public string purseInitConcCode
        { get; set; }
        /// <summary>
        /// 预置内容设置试验结论
        /// </summary>
        public string presetContentSetConcCode
        { get; set; }
        /// <summary>
        /// 预置内容检查试验结论
        /// </summary>
        public string presetContentCheckConcCode
        { get; set; }
        /// <summary>
        /// 控制功能试验结论
        /// </summary>
        public string controlFuncConcCode
        { get; set; }
        /// <summary>
        /// 显示功能试验结论
        /// </summary>
        public string displayFuncConcCode
        { get; set; }
        /// <summary>
        /// HPLC芯片认证结果试验结论
        /// </summary>
        public string hplcCertConcCode
        { get; set; }
        /// <summary>
        /// 绝缘电阻试验试验结论
        /// </summary>
        public string insulationConc
        { get; set; }
        /// <summary>
        /// 电价读取成功标志
        /// </summary>
        public string elecpriceReadFlag
        { get; set; }
        /// <summary>
        /// 通讯模块互换能力试验结论
        /// </summary>
        public string metcotrvalConcCode
        { get; set; }
        /// <summary>
        /// 电能表最大需量功能试验结论
        /// </summary>
        public string maxDemandFuncConcCode
        { get; set; }
        /// <summary>
        /// 环境温度影响试验结论
        /// </summary>
        public string effectEnvTempConcCode
        { get; set; }
        /// <summary>
        /// 电压影响试验结论
        /// </summary>
        public string voltEffectConcCode
        { get; set; }
        /// <summary>
        /// 频率影响试验结论
        /// </summary>
        public string freqEffectConcCode
        { get; set; }
        /// <summary>
        /// 逆相序影响试验结论
        /// </summary>
        public string invPhaseEffectConcCode
        { get; set; }
        /// <summary>
        /// 电压不平衡试验结论
        /// </summary>
        public string voltUnbalanceConcCode
        { get; set; }
        /// <summary>
        /// 电流电压线路谐波分量试验结论
        /// </summary>
        public string harmonicCompConcCode
        { get; set; }
        /// <summary>
        /// 交流线路直流偶次谐波试验结论
        /// </summary>
        public string evenHarmonicConcCode
        { get; set; }
        /// <summary>
        /// 交流电流线路奇次谐波试验结论
        /// </summary>
        public string oddHarmonicConcCode
        { get; set; }
        /// <summary>
        /// 交流电流线路中次谐波试验结论
        /// </summary>
        public string firHarmonicConcCode
        { get; set; }
        /// <summary>
        /// 外磁场影响试验试验结论
        /// </summary>
        public string effectExtFieldConcCode
        { get; set; }
        /// <summary>
        /// 外部恒定磁场影响试验结论
        /// </summary>
        public string extConEffectConcCode
        { get; set; }
        /// <summary>
        /// 温度对日计时误差影响试验结论
        /// </summary>
        public string effectEnvErrorConcCode
        { get; set; }
        /// <summary>
        /// 电源电压影响试验结论
        /// </summary>
        public string suppVoltEffectConcCode
        { get; set; }
        /// <summary>
        /// 短时过电压影响试验结论
        /// </summary>
        public string overVoltEffectConcCode
        { get; set; }
        /// <summary>
        /// 短时过电流影响试验结论
        /// </summary>
        public string overCurEffectConcCode
        { get; set; }
        /// <summary>
        /// 自热影响试验结论
        /// </summary>
        public string selfHeatEffecfConcCode
        { get; set; }
        /// <summary>
        /// 温升影响试验结论
        /// </summary>
        public string eleTempEffectConcCode
        { get; set; }
        /// <summary>
        /// 接地故障抑制试验结论
        /// </summary>
        public string groundInhiConcCode
        { get; set; }
        /// <summary>
        /// 脉冲电压试验结论
        /// </summary>
        public string pulseVoltConcCode
        { get; set; }
        /// <summary>
        /// 绝缘性能试验结论
        /// </summary>
        public string insulatePropConcCode
        { get; set; }
        /// <summary>
        /// 防尘试验结论
        /// </summary>
        public string dustproofConcCode
        { get; set; }
        /// <summary>
        /// 防水试验结论
        /// </summary>
        public string waterproofConcCode
        { get; set; }
        /// <summary>
        /// 弹簧锤试验结论
        /// </summary>
        public string springHammerConcCode
        { get; set; }
        /// <summary>
        /// 电能表冲击试验结论
        /// </summary>
        public string atteckMetConcCode
        { get; set; }
        /// <summary>
        /// 振动试验结论
        /// </summary>
        public string vibrationConcCode
        { get; set; }
        /// <summary>
        /// 耐热和阻燃试验结论
        /// </summary>
        public string hearFlameConcCode
        { get; set; }
        /// <summary>
        /// 卡座试验结论
        /// </summary>
        public string deckConcCode
        { get; set; }
        /// <summary>
        /// 负荷开关试验结论
        /// </summary>
        public string loadSwitchConcCode
        { get; set; }
        /// <summary>
        /// 接线端子压力试验结论
        /// </summary>
        public string terminalPressConcCode
        { get; set; }
        /// <summary>
        /// 电气间隙和爬电距离试验结论
        /// </summary>
        public string creepageDisConcCode
        { get; set; }
        /// <summary>
        /// 高温试验结论
        /// </summary>
        public string highTempConcCode
        { get; set; }
        /// <summary>
        /// 低温试验结论
        /// </summary>
        public string lowTempConcCode
        { get; set; }
        /// <summary>
        /// 交变湿热试验结论
        /// </summary>
        public string alterHotHumidConcCode
        { get; set; }
        /// <summary>
        /// 阳光辐射试验结论
        /// </summary>
        public string radSunConcCode
        { get; set; }
        /// <summary>
        /// 静电放电抗扰度试验结论
        /// </summary>
        public string eleDisImmConcCode
        { get; set; }
        /// <summary>
        /// 快速瞬变脉冲群抗扰度试验结论
        /// </summary>
        public string fastTranImmConcCode
        { get; set; }
        /// <summary>
        /// 浪涌抗扰度试验结论
        /// </summary>
        public string surgeImmConcCode
        { get; set; }
        /// <summary>
        /// 射频电磁场抗扰度试验结论
        /// </summary>
        public string rfEleImmConcCode
        { get; set; }
        /// <summary>
        /// 射频场感应传导骚扰抗扰度结论
        /// </summary>
        public string rfIndImmConcCode
        { get; set; }
        /// <summary>
        /// 衰减震荡波抗扰度试验结论
        /// </summary>
        public string attenShockImmConcCode
        { get; set; }
        /// <summary>
        /// 辐射骚扰试验结论
        /// </summary>
        public string radDisturbanceConcCode
        { get; set; }
        /// <summary>
        /// 传导骚扰试验结论
        /// </summary>
        public string conductDisConcCode
        { get; set; }
        /// <summary>
        /// 无线电干扰抑制试验结论
        /// </summary>
        public string radioInterSuppConcCode
        { get; set; }
        /// <summary>
        /// 脉冲输出功能试验结论
        /// </summary>
        public string pulseOutFuncConcCode
        { get; set; }
        /// <summary>
        /// 测量及监测功能试验结论
        /// </summary>
        public string measMonFuncConcCode
        { get; set; }
        /// <summary>
        /// 数据存储功能试验结论
        /// </summary>
        public string dataSaveFuncConcCode
        { get; set; }
        /// <summary>
        /// 扩展功能试验结论
        /// </summary>
        public string extFuncConcCode
        { get; set; }
        /// <summary>
        /// 电价切换试验结论
        /// </summary>
        public string eleSwitchConcCode
        { get; set; }
        /// <summary>
        /// 电能表预置内容检查试验结论
        /// </summary>
        public string preContenrChkConcCode
        { get; set; }
        /// <summary>
        /// 数据传输线抗干扰试验结论
        /// </summary>
        public string dataTranIntConcCode
        { get; set; }
        /// <summary>
        /// 费控功能验证试验结论
        /// </summary>
        public string costControlVerConcCode
        { get; set; }
        /// <summary>
        /// 型式
        /// </summary>
        public string pat
        { get; set; }
        /// <summary>
        /// 结构试验结论
        /// </summary>
        public string structureConcCode
        { get; set; }
        /// <summary>
        /// 工艺试验结论
        /// </summary>
        public string craftConcCode
        { get; set; }
        /// <summary>
        /// 元器件试验结论
        /// </summary>
        public string componentConcCode
        { get; set; }
        /// <summary>
        /// 软件版本
        /// </summary>
        public string swVer
        { get; set; }
        /// <summary>
        /// 电压缓升缓降试验结论
        /// </summary>
        public string tvSloudConcCode
        { get; set; }
        /// <summary>
        /// 温升试验结论
        /// </summary>
        public string tempUpConcCode
        { get; set; }
        /// <summary>
        /// 电流回路阻抗测试试验结论
        /// </summary>
        public string culoopStopConcCode
        { get; set; }
        /// <summary>
        /// 计时功能试验结论
        /// </summary>
        public string timFuncConcCode
        { get; set; }
        /// <summary>
        /// 停电抄表功能试验结论
        /// </summary>
        public string poweroffMrFuncConcCode
        { get; set; }
        /// <summary>
        /// 负荷记录功能试验结论
        /// </summary>
        public string loadRecodeConcCode
        { get; set; }
        /// <summary>
        /// 工频磁场试验结论
        /// </summary>
        public string fieldConcCode
        { get; set; }
        /// <summary>
        /// 卡座抗高电压冲击试验结论
        /// </summary>
        public string metDeckComtvConcCode
        { get; set; }
        /// <summary>
        /// 极限工作环境试验结论
        /// </summary>
        public string limWorConcCode
        { get; set; }
        /// <summary>
        /// 高温升压试验结论
        /// </summary>
        public string htUppreConcCode
        { get; set; }
        /// <summary>
        /// 密钥更新试验结论
        /// </summary>
        public string keyUpdateConcCode
        { get; set; }
        /// <summary>
        /// 参数更新试验结论
        /// </summary>
        public string parUpdateConcCode
        { get; set; }
        /// <summary>
        /// 功率极限消耗试验结论
        /// </summary>
        public string powerupConcCode
        { get; set; }
        /// <summary>
        /// 日期时间试验结论
        /// </summary>
        public string dateTimeConcCode
        { get; set; }
        /// <summary>
        /// 检定项结论1
        /// </summary>
        public string veriItemConcCode1
        { get; set; }
        /// <summary>
        /// 检定项结论2
        /// </summary>
        public string veriItemConcCode2
        { get; set; }
        /// <summary>
        /// 初始固有误差试验结论
        /// </summary>
        public string inierrConcCode
        { get; set; }
        /// <summary>
        /// 电子指示器电能示值组合误差结论
        /// </summary>
        public string elecerrConcCode
        { get; set; }
        /// <summary>
        /// 由电源供电的时钟试验结论
        /// </summary>
        public string powClockConcCode
        { get; set; }
        /// <summary>
        /// 采用备用电源工作的时钟试验结论
        /// </summary>
        public string backpowClockConcCode
        { get; set; }
        /// <summary>
        /// 环境温度对时钟准确度的影响结论
        /// </summary>
        public string envtempClockConcCode
        { get; set; }
        /// <summary>
        /// 抗其他影响量试验结论
        /// </summary>
        public string influenceConcCode
        { get; set; }
        /// <summary>
        /// 电压线路功率消耗试验结论
        /// </summary>
        public string voltPowerConcCode
        { get; set; }
        /// <summary>
        /// 电流线路功率消耗试验结论
        /// </summary>
        public string currentPowerConcCode
        { get; set; }
        /// <summary>
        /// 辅助电源线路功率消耗试验结论
        /// </summary>
        public string assistPowerConcCode
        { get; set; }
        /// <summary>
        /// 多功能信号输出结论
        /// </summary>
        public string multiSignalConcCode
        { get; set; }
        /// <summary>
        /// 保电功能结论
        /// </summary>
        public string powerProtectConcCode
        { get; set; }
        /// <summary>
        /// 电压暂降和短时中断试验结论
        /// </summary>
        public string voltInterruptConcCode
        { get; set; }
        /// <summary>
        /// 静电放电试验结论
        /// </summary>
        public string esdConcCode
        { get; set; }
        /// <summary>
        /// 射频电磁场无电流试验结论
        /// </summary>
        public string nocurrentRfemfConcCode
        { get; set; }
        /// <summary>
        /// 射频电磁场有电流试验结论
        /// </summary>
        public string currentRfemfConcCode
        { get; set; }
        /// <summary>
        /// 快速瞬变脉冲群试验结论
        /// </summary>
        public string eftConcCode
        { get; set; }
        /// <summary>
        /// 射频场感应的传导干扰试验结论
        /// </summary>
        public string rfEmiConcCode
        { get; set; }
        /// <summary>
        /// 传导差模电流干扰试验结论
        /// </summary>
        public string diffmodeCurinterfConcCode
        { get; set; }
        /// <summary>
        /// 浪涌试验结论
        /// </summary>
        public string surgeConcCode
        { get; set; }
        /// <summary>
        /// 振铃波试验结论
        /// </summary>
        public string ringwavwConcCode
        { get; set; }
        /// <summary>
        /// 阻尼振荡波试验结论
        /// </summary>
        public string dampedOscilConcCode
        { get; set; }
        /// <summary>
        /// 外部恒定磁场试验结论
        /// </summary>
        public string exConstmfConcCode
        { get; set; }
        /// <summary>
        /// 外部工频磁场试验结论
        /// </summary>
        public string exPfmfConcCode
        { get; set; }
        /// <summary>
        /// 外部工频磁场无负载试验结论
        /// </summary>
        public string exPfmfNoloadConcCode
        { get; set; }
        /// <summary>
        /// 外部工频磁场干扰试验结论
        /// </summary>
        public string exPfmfInterfConcCode
        { get; set; }
        /// <summary>
        /// 耐久性试验结论
        /// </summary>
        public string duraConcCode
        { get; set; }
        /// <summary>
        /// 电能表温度限值及耐热结论
        /// </summary>
        public string heatResistConcCode
        { get; set; }
        /// <summary>
        /// 防火焰蔓延结论
        /// </summary>
        public string preventFlameConcCode
        { get; set; }
        /// <summary>
        /// RS485通信结论
        /// </summary>
        public string rs485ConcCode
        { get; set; }
        /// <summary>
        /// 微功率无线通信结论
        /// </summary>
        public string microWirelesscommConcCode
        { get; set; }
        /// <summary>
        /// 实际交流电压试验结论
        /// </summary>
        public string acVoltConcCode { get; set; }

    }

    /// <summary>
    /// 电能表基本误差试验结论
    /// </summary>
    internal class VBasicerrMeterConcItem
    {
        /// <summary>
        /// 电能表综合结论记录标识 
        /// </summary>
        public string veriMeterRsltId
        { get; set; }
        /// <summary>
        /// 地区代码 
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// </summary>        /// 供电单位编号
        /// </summary>
        public string psOrgNo
        { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId
        { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo
        { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode
        { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo
        { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls
        { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo
        { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo
        { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo
        { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo
        { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo
        { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate
        { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn
        { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn
        { get; set; }
        /// <summary>
        /// 有效标志 
        /// </summary>
        public string validFlag
        { get; set; }
        /// <summary>
        /// 功率方向 
        /// </summary>
        public string bothWayPowerFlag
        { get; set; }
        /// <summary>
        /// 电流相别 
        /// </summary>
        public string curPhaseCode
        { get; set; }
        /// <summary>
        /// 电流负载 
        /// </summary>
        public string loadCurrent
        { get; set; }
        /// <summary>
        /// 电压比值
        /// </summary>
        public string loadVoltage
        { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public string trialFreq
        { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf
        { get; set; }
        /// <summary>
        /// 检验脉冲数
        /// </summary>
        public string detectCircle
        { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling
        { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string actlError
        { get; set; }
        /// <summary>
        /// 误差平均值
        /// </summary>
        public string aveErr
        { get; set; }
        /// <summary>
        /// 误差化整值
        /// </summary>
        public string intConvertErr
        { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp
        { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown
        { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }

    }

    /// <summary>
    /// 电能表时钟示值误差
    /// </summary>
    internal class VClockValueMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary
        /// 地区代码
        /// </summary>
        public string areaCode
        { get; set; }
        /// <summary
        /// 供电单位编号
        /// </summary>
        public string psOrgNo
        { get; set; }
        /// <summary
        /// 设备标识
        /// </summary>
        public string devId
        { get; set; }
        /// <summary
        /// 资产编号
        /// </summary>
        public string assetNo
        { get; set; }
        /// <summary
        /// 条形码
        /// </summary>
        public string barCode
        { get; set; }
        /// <summary
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo
        { get; set; }
        /// <summary
        /// 设备分类
        /// </summary>
        public string devCls
        { get; set; }
        /// <summary
        /// 系统编号
        /// </summary>
        public string sysNo
        { get; set; }
        /// <summary
        /// 设备档案编号
        /// </summary>
        public string plantNo
        { get; set; }
        /// <summary
        /// 设备单元编号
        /// </summary>
        public string plantElementNo
        { get; set; }
        /// <summary
        /// 专机编号
        /// </summary>
        public string machNo
        { get; set; }
        /// <summary
        /// 表位编号
        /// </summary>
        public string devSeatNo
        { get; set; }
        /// <summary
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate
        { get; set; }
        /// <summary
        /// 小项参数顺序号
        /// </summary>
        public string sn
        { get; set; }
        /// <summary
        /// 检定点的序号
        /// </summary>
        public string veriPointSn
        { get; set; }
        /// <summary
        /// 有效标志
        /// </summary>
        public string validFlag
        { get; set; }
        /// <summary
        /// 标准日期
        /// </summary>
        public string stdDate
        { get; set; }
        /// <summary
        /// 电表日期
        /// </summary>
        public string meterDate
        { get; set; }
        /// <summary
        /// 时间差值
        /// </summary>
        public string timeErr
        { get; set; }
        /// <summary
        /// 显示的时刻
        /// </summary>
        public string meterValue
        { get; set; }
        /// <summary
        /// 标准时刻
        /// </summary>
        public string stdValue
        { get; set; }
        /// <summary
        /// 结论
        /// </summary>
        public string checkConc
        { get; set; }
        /// <summary
        /// 写入时间
        /// </summary>
        public string writeDate { get; set; }

    }

    /// <summary>
    /// 电能表通讯测试
    /// </summary>
    internal class VComminicatMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }

    }


    /// <summary>
    /// 电能表误差一致性试验
    /// </summary>
    internal class VConsistMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 圈数
        /// </summary>
        public string pules { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 误差
        /// </summary>
        public string allError { get; set; }
        /// <summary>
        /// 化整误差
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 所有表位平均误差
        /// </summary>
        public string allAvgError { get; set; }
        /// <summary>
        /// 所有表位化整值平均误差
        /// </summary>
        public string allIntError { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 误差平均
        /// </summary>
        public string testAvgErr { get; set; }
        /// <summary>
        /// 一次误差
        /// </summary>
        public string onceErr { get; set; }
        /// <summary>
        /// 一次平均误差
        /// </summary>
        public string avgOnceErr { get; set; }
        /// <summary>
        /// 一次化整误差
        /// </summary>
        public string intOnceErr { get; set; }
        /// <summary>
        /// 二次误差
        /// </summary>
        public string twiceErr { get; set; }
        /// <summary>
        /// 二次平均误差
        /// </summary>
        public string avgTwiceErr { get; set; }
        /// <summary>
        /// 二次化整误差
        /// </summary>
        public string intTwiceErr { get; set; }


    }
    /// <summary>
    /// 电能表常数试验结论
    /// </summary>
    internal class VConstMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 实测脉冲数
        /// </summary>
        public string realPules { get; set; }
        /// <summary>
        /// 起始度数
        /// </summary>
        public string startReading { get; set; }
        /// <summary>
        /// 结束度数
        /// </summary>
        public string endReading { get; set; }
        /// <summary>
        /// 走字差值
        /// </summary>
        public string diffReading { get; set; }
        /// <summary>
        /// 标准表度数
        /// </summary>
        public string standardReading { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 常数试验
        /// </summary>
        public string constConcCode { get; set; }
        /// <summary>
        /// 常数误差
        /// </summary>
        public string constErr { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 费率起始时间
        /// </summary>
        public string feeStartTime { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public string rate { get; set; }
        /// <summary>
        /// 控制方式
        /// </summary>
        public string controlMethod { get; set; }
        /// <summary>
        /// 理论脉冲数
        /// </summary>
        public string qualifiedPules { get; set; }
        /// <summary>
        /// 总分电量值
        /// </summary>
        public string divideElectricQuantity { get; set; }
        /// <summary>
        /// 示值误差
        /// </summary>
        public string valueConcCode { get; set; }
        /// <summary>
        /// 装拆起始度数
        /// </summary>
        public string irLastReading { get; set; }
        /// <summary>
        /// 示数类型
        /// </summary>
        public string readType { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }

    }

    /// <summary>
    /// 电能表潜动试验结论
    /// </summary>
    internal class vCreepingMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 常数试验
        /// </summary>
        public string constConcCode { get; set; }
        /// <summary>
        /// 电压比值
        /// </summary>
        public string loadVoltage { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string volt { get; set; }
        /// <summary>
        /// 脉冲数
        /// </summary>
        public string pules { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 检测时间
        /// </summary>
        public string testTime { get; set; }
        /// <summary>
        /// 测试圈数
        /// </summary>
        public string testCircleNum { get; set; }
        /// <summary>
        /// 实际时间
        /// </summary>
        public string realTestTime { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }


    }

    /// <summary>
    /// 电能表日计时误差结论
    /// </summary>
    internal class vDayerrMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 秒脉冲频率
        /// </summary>
        public string secPiles { get; set; }
        /// <summary>
        /// 测试时长
        /// </summary>
        public string testTime { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 误差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 平均误差
        /// </summary>
        public string testAvgErr { get; set; }
        /// <summary>
        /// 化整误差
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 误差限
        /// </summary>
        public string errAbs { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }


    }

    /// <summary>
    /// 电能表需量示值误差结论
    /// </summary>
    public class vDemandvalMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 需量周期时间
        /// </summary>
        public string demandPeriod { get; set; }
        /// <summary>
        /// 滑差时间
        /// </summary>
        public string demandTime { get; set; }
        /// <summary>
        /// 滑差次数
        /// </summary>
        public string demandInterval { get; set; }
        /// <summary>
        /// 实际需量
        /// </summary>
        public string realDemand { get; set; }
        /// <summary>
        /// 实际周期
        /// </summary>
        public string realPeriod { get; set; }
        /// <summary>
        /// 需量示值误差
        /// </summary>
        public string demandValueErr { get; set; }
        /// <summary>
        /// 标准表需量值
        /// </summary>
        public string demandStandard { get; set; }
        /// <summary>
        /// 需量示值误差限
        /// </summary>
        public string demandValueErrAbs { get; set; }
        /// <summary>
        /// 需量清零结果
        /// </summary>
        public string clearDataRst { get; set; }
        /// <summary>
        /// 示值误差结论
        /// </summary>
        public string valueConcCode { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 控制方法
        /// </summary>
        public string controlMethod { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDowm { get; set; }
        /// <summary>
        /// 需量示值误差化整值
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 被检表需量值
        /// </summary>
        public string demandMeter { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }


    }

    /// <summary>
    /// 电能表需量周期误差结论
    /// </summary>
    internal class vDemandMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 需量周期时间
        /// </summary>
        public string demandPeriod { get; set; }
        /// <summary>
        /// 滑差时间
        /// </summary>
        public string demandTime { get; set; }
        /// <summary>
        /// 滑差次数
        /// </summary>
        public string demandInterval { get; set; }
        /// <summary>
        /// 实际需量
        /// </summary>
        public string realDemand { get; set; }
        /// <summary>
        /// 实际周期
        /// </summary>
        public string realPeriod { get; set; }
        /// <summary>
        /// 需量周期误差
        /// </summary>
        public string demandPeriodErr { get; set; }
        /// <summary>
        /// 标准表需量值
        /// </summary>
        public string demandStandard { get; set; }
        /// <summary>
        /// 需量周期误差限
        /// </summary>
        public string demandPeriodErrAbs { get; set; }
        /// <summary>
        /// 需量清零结果
        /// </summary>
        public string clearDataRst { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDowm { get; set; }
        /// <summary>
        /// 周期误差结论
        /// </summary>
        public string periodConcCode { get; set; }
        /// <summary>
        /// 控制方法
        /// </summary>
        public string controlMethod { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }


    }


    /// <summary>
    /// 电能表剩余电量递减试验结论
    /// </summary>
    internal class vEqMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 总电量
        /// </summary>
        public string totalEq { get; set; }
        /// <summary>
        /// 剩余电量
        /// </summary>
        public string surplusEq { get; set; }
        /// <summary>
        /// 当前电价
        /// </summary>
        public string currElecPrice { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表误差变差试验结论
    /// </summary>
    internal class vErrorMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 圈数
        /// </summary>
        public string pules { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 一次误差
        /// </summary>
        public string onceErr { get; set; }
        /// <summary>
        /// 一次平均误差
        /// </summary>
        public string avgOnceErr { get; set; }
        /// <summary>
        /// 一次化整误差
        /// </summary>
        public string intOnceErr { get; set; }
        /// <summary>
        /// 二次误差
        /// </summary>
        public string twiceErr { get; set; }
        /// <summary>
        /// 二次平均误差
        /// </summary>
        public string avgTwiceErr { get; set; }
        /// <summary>
        /// 二次化整误差
        /// </summary>
        public string intTwiceErr { get; set; }
        /// <summary>
        /// 误差变差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 电能表密钥下装结论
    /// </summary>
    class vEsamMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 密钥类型
        /// </summary>
        public string keyType { get; set; }
        /// <summary>
        /// 密钥状态
        /// </summary>
        public string keyStatus { get; set; }
        /// <summary>
        /// 密钥条数
        /// </summary>
        public string keyNum { get; set; }
        /// <summary>
        /// 密钥版本
        /// </summary>
        public string keyVer { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }


    /// <summary>
    /// 电能表费控安全认证试验结论
    /// </summary>
    class vEsamSecMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// ESAM序列号
        /// </summary>
        public string esamNo { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 电能表分项事件记录功能
    /// </summary>
    class vEventRcdMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定 / 校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 过载时间
        /// </summary>
        public string overloadTime { get; set; }
        /// <summary>
        /// 恢复等待时间
        /// </summary>
        public string recoverTime { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 脉冲数
        /// </summary>
        public string pules { get; set; }
    }

    /// <summary>
    /// 电能表费率和时段功能
    /// </summary>
    class vFeeMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 电流相别
        /// </summary>
        public string curPhaseCode { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 电能表记度器示值组合误差
    /// </summary>
    class vHutCombinaMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public string feeRatio { get; set; }
        /// <summary>
        /// 控制方式
        /// </summary>
        public string controlWay { get; set; }
        /// <summary>
        /// 走字时间
        /// </summary>
        public string irTime { get; set; }
        /// <summary>
        /// 走字度数
        /// </summary>
        public string irReading { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 承压(1为1%)
        /// </summary>
        public string voltage { get; set; }
        /// <summary>
        /// 总分电量值差(kWh)
        /// </summary>
        public string totalReadingErr { get; set; }
        /// <summary>
        /// 总示值增量
        /// </summary>
        public string totalIncrement { get; set; }
        /// <summary>
        /// 各费率示值增量和
        /// </summary>
        public string sumerAllIncrement { get; set; }
        /// <summary>
        /// 尖示值增量
        /// </summary>
        public string sharpIncrement { get; set; }
        /// <summary>
        /// 峰示值增量
        /// </summary>
        public string peakIncrement { get; set; }
        /// <summary>
        /// 平示值增量
        /// </summary>
        public string flatIncrement { get; set; }
        /// <summary>
        /// 谷示值增量
        /// </summary>
        public string valleyIncrement { get; set; }
        /// <summary>
        /// 示值组合误差
        /// </summary>
        public string valueConcCode { get; set; }
        /// <summary>
        /// 费率示值
        /// </summary>
        public string feeValue { get; set; }
        /// <summary>
        /// 起始示值
        /// </summary>
        public string startValue { get; set; }
        /// <summary>
        /// 结束示值
        /// </summary>
        public string endValue { get; set; }
        /// <summary>
        /// 电能增量
        /// </summary>
        public string eleIncrement { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 其他示值增量1
        /// </summary>
        public string otherIncrementOne { get; set; }
        /// <summary>
        /// 其他示值增量2
        /// </summary>
        public string otherIncrementTwo { get; set; }
    }

    /// <summary>
    /// 电能表影响量试验
    /// </summary>
    class vInfluenQtyMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 影响量试验项目
        /// </summary>
        public string effectTestItem { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string veriConc { get; set; }
    }
    /// <summary>
    /// 电能表外观检查结论
    /// </summary>
    class vIntuitMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 检修内容
        /// </summary>
        public string chkCont { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表最大需量周期误差结论
    /// </summary>
    class vMaxDmdErrMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary> 
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定 / 校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 电压负载
        /// </summary>
        public string loadVoltage { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public string trialFreq { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 误差
        /// </summary>
        public string dmdError { get; set; }
        /// <summary>
        /// 平均误差
        /// </summary>
        public string testAvgErr { get; set; }
        /// <summary>
        /// 化整误差
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 写入时间
        /// </summary>
        public string writeDate { get; set; }
        /// <summary>
        /// 处理标志
        /// </summary>
        public string handleFlag { get; set; }
        /// <summary>
        /// 处理时间
        /// </summary>
        public string handleDate { get; set; }
    }


    /// <summary>
    /// 电能表测量重复性试验(新规)
    /// </summary>
    class vMeasureRptMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 标准偏差限
        /// </summary>
        public string deviationLimt { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string errDatas { get; set; }
        /// <summary>
        /// 平均误差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 标准偏差
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表电流过载试验结论
    /// </summary>
    class vOverloadMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 过载时间
        /// </summary>
        public string overloadTime { get; set; }
        /// <summary>
        /// 升降电流等待时间
        /// </summary>
        public string waitTime { get; set; }
        /// <summary>
        /// 脉冲数
        /// </summary>
        public string pules { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string actlError { get; set; }
        /// <summary>
        /// 平均误差
        /// </summary>
        public string testAvgErr { get; set; }
        /// <summary>
        /// 化整误差
        /// </summary>
        public string intConverterErr { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表485密码修改
    /// </summary>
    class vPwdChangeMeterConc
    {


        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 密码级别
        /// </summary>
        public string passwordLevel { get; set; }
        /// <summary>
        /// 原密码
        /// </summary>
        public string oldPassword { get; set; }
        /// <summary>
        /// 新密码
        /// </summary>
        public string newPassword { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }


    /// <summary>
    /// 电能计量功能
    /// </summary>
    class vPowerMeasMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 电流相别
        /// </summary>
        public string curPhaseCode { get; set; }
        /// <summary>
        /// 误差一致性下限
        /// </summary>
        public string consistDown { get; set; }
        /// <summary>
        /// 误差一致性上限
        /// </summary>
        public string consistUp { get; set; }
        /// <summary>
        /// 电压比例
        /// </summary>
        public string voltRatio { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 采样间隔
        /// </summary>
        public string simplingSpace { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
    }
    /// <summary>
    /// 电能表功率消耗结论
    /// </summary>
    class vPowerMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电压回路有功功率
        /// </summary>
        public string volActPower { get; set; }
        /// <summary>
        /// 电压回路视在功率
        /// </summary>
        public string volInsPower { get; set; }
        /// <summary>
        /// 电流回路有功功率
        /// </summary>
        public string curActPower { get; set; }
        /// <summary>
        /// 电流回路视在功率
        /// </summary>
        public string curInsPower { get; set; }
        /// <summary>
        /// 电压回路有功功率误差限
        /// </summary>
        public string volActPowerErr { get; set; }
        /// <summary>
        /// 电压回路视在功率误差限
        /// </summary>
        public string volInsPowerErr { get; set; }
        /// <summary>
        /// 电流回路有功功率误差限
        /// </summary>
        public string curActPowerErr { get; set; }
        /// <summary>
        /// 电流回路视在功率误差限
        /// </summary>
        public string curInsPowerErr { get; set; }
        /// <summary>
        /// 电压回路有功功率结论
        /// </summary>
        public string volActPowerResult { get; set; }
        /// <summary>
        /// 电压回路视在功率结论
        /// </summary>
        public string volInsPowerResult { get; set; }
        /// <summary>
        /// 电流回路有功功率结论
        /// </summary>
        public string curActPowerResult { get; set; }
        /// <summary>
        /// 电流回路视在功率结论
        /// </summary>
        public string curInsPowerResult { get; set; }
        /// <summary>
        /// 试验项目
        /// </summary>
        public string trialProj { get; set; }
        /// <summary>
        /// 误差限
        /// </summary>
        public string errAbs { get; set; }
        /// <summary>
        /// 电能表功耗试验项目
        /// </summary>
        public string powerConsumType { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表预置参数检查
    /// </summary>
    class vPreCheckMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 数据项名称
        /// </summary>
        public string dataName { get; set; }
        /// <summary>
        /// 数据标识
        /// </summary>
        public string dataId { get; set; }
        /// <summary>
        /// 控制码
        /// </summary>
        public string controlCode { get; set; }
        /// <summary>
        /// 数据格式
        /// </summary>
        public string dataFormat { get; set; }
        /// <summary>
        /// 数据块标志
        /// </summary>
        public string dataBlockFlag { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public string standardValue { get; set; }
        /// <summary>
        /// 上限
        /// </summary>
        public string deterUpperLimit { get; set; }
        /// <summary>
        /// 下限
        /// </summary>
        public string deterLowerLimit { get; set; }
        /// <summary>
        /// 实际值
        /// </summary>
        public string realValue { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 电能表预置参数设置
    /// </summary>
    class vPreParamMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 数据项名称
        /// </summary>
        public string dataName { get; set; }
        /// <summary>
        /// 数据标识
        /// </summary>
        public string dataId { get; set; }
        /// <summary>
        /// 控制码
        /// </summary>
        public string controlCode { get; set; }
        /// <summary>
        /// 数据格式
        /// </summary>
        public string dataFormat { get; set; }
        /// <summary>
        /// 数据块标志
        /// </summary>
        public string dataBlockFlag { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public string standardValue { get; set; }
        /// <summary>
        /// 延时等待时间
        /// </summary>
        public string delayWaitTime { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string loginPwd { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表规约一致性检查结论
    /// </summary>
    class vStandardMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 数据标识码
        /// </summary>
        public string dataFlag { get; set; }
        /// <summary>
        /// 设定值
        /// </summary>
        public string settingValue { get; set; }
        /// <summary>
        /// 读取值
        /// </summary>
        public string readValue { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 判定依据
        /// </summary>
        public string chkBasis { get; set; }
    }
    /// <summary>
    /// 电能表起动试验结论
    /// </summary>
    class vStartingMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 起动电流
        /// </summary>
        public string current { get; set; }
        /// <summary>
        /// 测试时长
        /// </summary>
        public string testTime { get; set; }
        /// <summary>
        /// 理论时间
        /// </summary>
        public string theorTime { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// ESAM序列号
        /// </summary>
        public string esamNo { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
    }
    /// <summary>
    /// 电能表时段投切误差结论
    /// </summary>
    class vTsMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public string rate { get; set; }
        /// <summary>
        /// 测试起始时间
        /// </summary>
        public string tsStartTime { get; set; }
        /// <summary>
        /// 实际投切时间
        /// </summary>
        public string tsRealTime { get; set; }
        /// <summary>
        /// 实现方式
        /// </summary>
        public string tsWay { get; set; }
        /// <summary>
        /// 投切误差
        /// </summary>
        public string tsErrConcCode { get; set; }
        /// <summary>
        /// 误差限
        /// </summary>
        public string errAbs { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string rv { get; set; }
        /// <summary>
        /// 时段起始时间
        /// </summary>
        public string startTime { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDowm { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 电能表负载电流升降变差试验结论
    /// </summary>
    class vVariationMeterConc
    {

        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 电流相别
        /// </summary>
        public string curPhaseCode { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 检验圈数
        /// </summary>
        public string detectCircle { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 升降电流等待时间
        /// </summary>
        public string waitTime { get; set; }
        /// <summary>
        /// 升流误差1
        /// </summary>
        public string upErr1 { get; set; }
        /// <summary>
        /// 升流误差2
        /// </summary>
        public string upErr2 { get; set; }
        /// <summary>
        /// 升流误差平均
        /// </summary>
        public string avgUpErr { get; set; }
        /// <summary>
        /// 升流化整误差
        /// </summary>
        public string intUpErr { get; set; }
        /// <summary>
        /// 降流误差1
        /// </summary>
        public string downErr1 { get; set; }
        /// <summary>
        /// 降流误差2
        /// </summary>
        public string downErr2 { get; set; }
        /// <summary>
        /// 降流误差平均
        /// </summary>
        public string avgDownErr { get; set; }
        /// <summary>
        /// 降流化整误差
        /// </summary>
        public string intDownErr { get; set; }
        /// <summary>
        /// 升降变差
        /// </summary>
        public string variationErr { get; set; }
        /// <summary>
        /// 升降化整变差
        /// </summary>
        public string intVariationErr { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表交流电压试验结论
    /// </summary>
    class vVoltMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 测试耐压值
        /// </summary>
        public string testVoltValue { get; set; }
        /// <summary>
        /// 耐压对象
        /// </summary>
        public string voltObj { get; set; }
        /// <summary>
        /// 试验日期
        /// </summary>
        public string testDate { get; set; }
        /// <summary>
        /// 测试时长
        /// </summary>
        public string testTime { get; set; }
        /// <summary>
        /// 漏电流阀值(毫安)
        /// </summary>
        public string leakCurrentLimit { get; set; }
        /// <summary>
        /// 表位漏电流阀值(毫安)
        /// </summary>
        public string positionLeakLimit { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }


    /// <summary>
    /// 电能表最大需量功能
    /// </summary>
    class vMaxDemandMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 电流相别
        /// </summary>
        public string curPhaseCode { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表载波通信性能试验结论
    /// </summary>
    class vWaveMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }


    /// <summary>
    /// 电能表最大需量清零
    /// </summary>
    class vResetDemandMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 清零后需量
        /// </summary>
        public string resetDemand { get; set; }
        /// <summary>
        /// 清零前需量
        /// </summary>
        public string demand { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表走字试验结论
    /// </summary>
    class vRunningMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 起始度数
        /// </summary>
        public string startReading { get; set; }
        /// <summary>
        /// 结束度数
        /// </summary>
        public string endReading { get; set; }
        /// <summary>
        /// 走字度数
        /// </summary>
        public string irReading { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public string rate { get; set; }
        /// <summary>
        /// 实现方式
        /// </summary>
        public string tsWay { get; set; }
        /// <summary>
        /// 起始费率时间
        /// </summary>
        public string feeStartTime { get; set; }
        /// <summary>
        /// 走字脉冲数
        /// </summary>
        public string irPules { get; set; }
        /// <summary>
        /// 标准表度数
        /// </summary>
        public string registerRead { get; set; }
        /// <summary>
        /// 电量误差
        /// </summary>
        public string arTsReadingErr { get; set; }
        /// <summary>
        /// 误差上限
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表费控拉闸试验结论
    /// </summary>
    class vSwitchoffMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表费控合闸试验结论
    /// </summary>
    class vSwitchonMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表广播校时试验
    /// </summary>
    class vTimingMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 采标信息
    /// </summary>
    class vCpInfo
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 彩标标识
        /// </summary>
        public string cpInfo { get; set; }
        /// <summary>
        /// 采标位置
        /// </summary>
        public string cpPosition { get; set; }
        /// <summary>
        /// 合格标志
        /// </summary>
        public string passFlag { get; set; }
        /// <summary>
        /// 检定时间
        /// </summary>
        public string detectDate { get; set; }
        /// <summary>
        /// 检定人员
        /// </summary>
        public string detecterNo { get; set; }
        /// <summary>
        /// 核验人员
        /// </summary>
        public string recheckerNo { get; set; }
    }
    /// <summary>
    /// 剩余电能量递减准确度表
    /// </summary>
    class vSurplusMeterConc
    {


        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// Eo累计用电能量增加数
        /// </summary>
        public string sumIncrease { get; set; }
        /// <summary>
        /// ΔE 剩余电能量减少数
        /// </summary>
        public string surplusReduce { get; set; }
        /// <summary>
        /// |E0-ΔE|误差值
        /// </summary>
        public string surplusValue { get; set; }
        /// <summary>
        /// 检定结论
        /// </summary>
        public string checkConc { get; set; }
    }

    /// <summary>
    /// 控制功能结论表
    /// </summary>
    class vControlMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 预置断电金额1
        /// </summary>
        public string settingBreakValue1 { get; set; }
        /// <summary>
        /// 预置报警金额1
        /// </summary>
        public string settingWarnValue1 { get; set; }
        /// <summary>
        /// 预置报警金额2
        /// </summary>
        public string settingWarnValue2 { get; set; }
        /// <summary>
        /// 实际断电金额1
        /// </summary>
        public string realBreakValue1 { get; set; }
        /// <summary>
        /// 实际报警金额1
        /// </summary>
        public string realWarnValue1 { get; set; }
        /// <summary>
        /// 实际报警金额2
        /// </summary>
        public string realWarnValue2 { get; set; }
        /// <summary>
        /// 检定结论
        /// </summary>
        public string veriConc { get; set; }
    }

    /// <summary>
    /// 电能表清零
    /// </summary>
    class VResetEqMeterConc
    {

        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 清零前电量
        /// </summary>
        public string eq { get; set; }
        /// <summary>
        /// 清零后电量
        /// </summary>
        public string resetEq { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 电能表标准偏差
    /// </summary>
    class vDeviationMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/ 校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流相别
        /// </summary>
        public string curPhaseCode { get; set; }
        /// <summary>
        /// 负载电流
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 电压比值
        /// </summary>
        public string loadVoltage { get; set; }
        /// <summary>
        /// 频率
        /// </summary>
        public string trialFreq { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 检验脉冲数
        /// </summary>
        public string detectCircle { get; set; }
        /// <summary>
        /// 采样次数
        /// </summary>
        public string simpling { get; set; }
        /// <summary>
        /// 实际误差
        /// </summary>
        public string allError { get; set; }
        /// <summary>
        /// 误差平均值
        /// </summary>
        public string aveErr { get; set; }
        /// <summary>
        /// 误差化整值
        /// </summary>
        public string intConvertErr { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string checkConc { get; set; }
    }
    /// <summary>
    /// 费率时段电能示值误差
    /// </summary>
    class vTimeErrorMeterConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 功率方向
        /// </summary>
        public string bothWayPowerFlag { get; set; }
        /// <summary>
        /// 电流负载
        /// </summary>
        public string loadCurrent { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string pf { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public string rate { get; set; }
        /// <summary>
        /// 控制方式
        /// </summary>
        public string controlWay { get; set; }
        /// <summary>
        /// 费率起始时间
        /// </summary>
        public string feeStartTime { get; set; }
        /// <summary>
        /// 走字时间(分钟)
        /// </summary>
        public string irTime { get; set; }
        /// <summary>
        /// 走字度数(千瓦时)
        /// </summary>
        public string irReading { get; set; }
        /// <summary>
        /// 误差上限（s/d）
        /// </summary>
        public string errUp { get; set; }
        /// <summary>
        /// 误差下限（s/d）
        /// </summary>
        public string errDown { get; set; }
        /// <summary>
        /// 电压(1为1%)
        /// </summary>
        public string voltage { get; set; }
        /// <summary>
        /// 示值误差
        /// </summary>
        public string valueConcCode { get; set; }
        /// <summary>
        /// 合格脉冲数
        /// </summary>
        public string qualifiedPules { get; set; }
        /// <summary>
        /// 总分电量值差(kWh)
        /// </summary>
        public string totalReadingErr { get; set; }
        /// <summary>
        /// 结论
        /// </summary>
        public string concCode { get; set; }
    }

    /// <summary>
    /// 远程控制试验结论
    /// </summary>
    class vRemoteCtrlTestConc
    {
        /// <summary>
        /// 电能表综合结论记录标识
        /// </summary>
        public string veriMeterRsltId { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 供电单位编号
        /// </summary>
        public string psOrgNo { get; set; }
        /// <summary>
        /// 设备标识
        /// </summary>
        public string devId { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        public string assetNo { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string barCode { get; set; }
        /// <summary>
        /// 检定任务单编号
        /// </summary>
        public string veriTaskNo { get; set; }
        /// <summary>
        /// 设备分类
        /// </summary>
        public string devCls { get; set; }
        /// <summary>
        /// 系统编号
        /// </summary>
        public string sysNo { get; set; }
        /// <summary>
        /// 设备档案编号
        /// </summary>
        public string plantNo { get; set; }
        /// <summary>
        /// 设备单元编号
        /// </summary>
        public string plantElementNo { get; set; }
        /// <summary>
        /// 专机编号
        /// </summary>
        public string machNo { get; set; }
        /// <summary>
        /// 表位编号
        /// </summary>
        public string devSeatNo { get; set; }
        /// <summary>
        /// 检定/校准日期
        /// </summary>
        public string veriCaliDate { get; set; }
        /// <summary>
        /// 小项参数顺序号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 检定点的序号
        /// </summary>
        public string veriPointSn { get; set; }
        /// <summary>
        /// 有效标志
        /// </summary>
        public string validFlag { get; set; }
        /// <summary>
        /// 检定结论
        /// </summary>
        public string checkConc { get; set; }
        /// <summary>
        /// 检测时间
        /// </summary>
        public string testTime { get; set; }
        /// <summary>
        /// 电压
        /// </summary>
        public string volt { get; set; }
        /// <summary>
        /// 电流
        /// </summary>
        public string cur { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public string powerFactor { get; set; }
        /// <summary>
        /// 试验项目
        /// </summary>
        public string trialProj { get; set; }
        /// <summary>
        /// 测试方法
        /// </summary>
        public string testMethod { get; set; }
        /// <summary>
        /// 跳闸延时时间
        /// </summary>
        public string tripDelayTime { get; set; }

    }
}