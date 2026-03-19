using System.ComponentModel;

namespace LYTest.DataManager
{
    public class PairUnit : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;


        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private string key;
        /// 关键字
        /// <summary>
        /// 关键字
        /// </summary>
        public string Key
        {
            get { return key; }
            set { key = value; 
                OnPropertyChanged("Key"); }
        }
        private object _value;

        public object Value
        {
            get { return _value; }
            set { _value = value; 
                OnPropertyChanged("Value"); }
        }

    }
}
