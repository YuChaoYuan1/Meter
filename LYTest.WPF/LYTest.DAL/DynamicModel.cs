using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace LYTest.DAL
{
    /// <summary>
    /// 动态属性类
    /// </summary>
    public class DynamicModel : DynamicObject
    {
        /// <summary>
        /// 存储在后台的数据源
        /// </summary>
        private readonly Dictionary<string, object> dic = new Dictionary<string, object>();

        /// <summary>
        /// 重写Set方法,通过set方法访问时不会添加新的属性
        /// </summary>
        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            if (dic.Keys.Contains(binder.Name))
            {
                dic[binder.Name] = value;
            }
            return true;
        }

        /// <summary>
        /// 重写get方法
        /// </summary>
        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            return dic.TryGetValue(binder.Name, out result);
        }

        public void SetProperty(string propertyName, object value)
        {
            if (value is string val)
                value = val.Trim();

            if (dic.Keys.Contains(propertyName))
            {
                dic[propertyName] = value;
            }
            else
            {
                dic.Add(propertyName, value);
            }
        }

        public object GetProperty(string propertyName)
        {
            if (propertyName == null) return null;

            if (dic.TryGetValue(propertyName, out object result))
            {
                if (result is string str)
                    return str.Trim();
                else
                    return result;
            }
            else
            {
                return 999;
            }
        }

        /// <summary>
        /// 获取所有属性
        /// </summary>
        public List<string> GetAllProperyName()
        {
            return dic.Keys.ToList();
        }
    }
}
