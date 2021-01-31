using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS7TrqCartWpf
{
    public class NewBuildAndSeqModel: INotifyPropertyChanged
    {
        const string MSG_EnterOrScanNewBuild = "Enter or scan in information for new Build.";
        const string MSG_EnterNewBuild = "Enter information for new Build.";
        const string MSG_Build_PartNumber = "Build  (Part Number):";
        const string MSG_Build = "Build:";

        string title ;
        string buildTitle;
        string build ;
        bool isLowTorque ;
        bool isHighTorque;
        bool isNormalTorque;
        string seqModelNo;
        string statusText;

        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                title = value;
                OnPropertyChanged("Title");
            }
        }

        public string BuildTitle
        {
            get
            {
                return buildTitle;
            }
            set
            {
                buildTitle = value;
                OnPropertyChanged("BuildTitle");
            }
        }

        public string Build
        {
            get
            {
                return build;
            }
            set
            {
                build = value;
                OnPropertyChanged("Build");
            }
        }

        public string SeqModelNo
        {
            get
            {
                return seqModelNo;
            }
            set
            {
                seqModelNo = value;
                OnPropertyChanged("SeqModelNo");
            }
        }

        public string StatusText
        {
            get
            {
                return statusText;
            }
            set
            {
                statusText = value;
                OnPropertyChanged("StatusText");
            }
        }

        public bool IsLowTorque
        {
            get
            {
                return isLowTorque;
            }
            set
            {
                isLowTorque = value;
                OnPropertyChanged("IsLowTorque");
            }
        }

        public bool IsHighTorque
        {
            get
            {
                return isHighTorque;
            }
            set
            {
                isHighTorque = value;
                OnPropertyChanged("IsHighTorque");
            }
        }

        public bool IsNormalTorque
        {
            get
            {
                return isNormalTorque;
            }
            set
            {
                isNormalTorque = value;
                OnPropertyChanged("IsNormalTorque");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
