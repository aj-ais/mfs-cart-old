using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DS7TrqCartWpf
{
    public class EditSequenceDataModel: INotifyPropertyChanged
    {
        ObservableCollection<TableModel> editStepTable;

        public ObservableCollection<TableModel> EditStepTable
        {
            get
            {
                return editStepTable;
            }
            set
            {
                editStepTable = value;
                OnPropertyChanged("EditStepTable");
            }
        }

        private string vehicleLabel;
        private string modelYearLabel;
        private string buildTypeLabel;
        private string areaLabel;
        private string equipmentLabel;
        private string descriptionLabel;

        private string vehicle;
        private string modelYear;
        private string buildType;
        private string area;
        private string equipment;
        private string description;

        private string currentStep;
        private string ctldStepDescription;
        private string numFastenersRequired;
        private string imageFilePath;
        private string fastPartNumber;
        private string upc;

        private string fna;
        private string highTorque;
        private string targetTorque;
        private string lowTorque;
        private string threshholdTorque;

        private string highAngle;
        private string targetAngle;
        private string lowAngle;

        private string ctrlRefTorque;
        
        private string downShiftSpeed;
        private string downShiftTorque;
        private string rundownSpeed;
        private string preFastThresholdTq;
        private ObservableCollection<string> torqueUnits;
        private string torqueUnit;

        private bool angleEnabled;
        private bool leftHandTightening;

        private bool hasChanged;
        public bool HasChanged
        {
            get
            {
                return hasChanged;
            }
            set
            {
                hasChanged = value;
            }
        }

        public string UPC
        {
            get
            {
                return upc;
            }
            set
            {
                upc = value;
                OnPropertyChanged("UPC");
            }
        }
        public string FastPartNumber
        {
            get
            {
                return fastPartNumber;
            }
            set
            {
                fastPartNumber = value;
                OnPropertyChanged("FastPartNumber");
            }
        }

        public string VehicleLabel
        {
            get
            {
                return vehicleLabel;
            }
            set
            {
                vehicleLabel = value;
                OnPropertyChanged("VehicleLabel");
            }
        }
        public string ModelYearLabel
        {
            get
            {
                return modelYearLabel;
            }
            set
            {
                modelYearLabel = value;
                OnPropertyChanged("ModelYearLabel");

            }
        }
        public string BuildTypeLabel
        {
            get
            {
                return buildTypeLabel;
            }
            set
            {
                buildTypeLabel = value;
                OnPropertyChanged("BuildTypeLabel");
            }
        }
        public string AreaLabel
        {
            get
            {
                return areaLabel;
            }
            set
            {
                areaLabel = value;
                OnPropertyChanged("AreaLabel");
            }
        }
        public string EquipmentLabel
        {
            get
            {
                return equipmentLabel;
            }
            set
            {
                equipmentLabel = value;
                OnPropertyChanged("EquipmentLabel");
            }
        }
        public string DescriptionLabel
        {
            get
            {
                return descriptionLabel;
            }
            set
            {
                descriptionLabel = value;
                OnPropertyChanged("DescriptionLabel");
            }
        }

        public string Vehicle
        {
            get
            {
                return vehicle;
            }
            set
            {
                vehicle = value;
                OnPropertyChanged("Vehicle");
            }
        }
        public string ModelYear
        {
            get
            {
                return modelYear;
            }
            set
            {
                modelYear = value;
                OnPropertyChanged("ModelYear");

            }
        }
        public string ThreshholdTorque
        {
            get
            {
                return threshholdTorque;
            }
            set
            {
                threshholdTorque = value;
                OnPropertyChanged("ThreshholdTorque");

            }
        }
        public string BuildType
        {
            get
            {
                return buildType;
            }
            set
            {
                buildType = value;
                OnPropertyChanged("BuildType");
            }
        }
        public string Area
        {
            get
            {
                return area;
            }
            set
            {
                area = value;
                OnPropertyChanged("Area");
            }
        }
        public string Equipment
        {
            get
            {
                return equipment;
            }
            set
            {
                equipment = value;
                OnPropertyChanged("Equipment");
            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }

        public string CurrentStep
        {
            get
            {
                return currentStep;
            }
            set
            {
                currentStep = value;
                OnPropertyChanged("CurrentStep");
            }
        }
        public string CtldStepDescription
        {
            get
            {
                return ctldStepDescription;
            }
            set
            {
                ctldStepDescription = value;
                OnPropertyChanged("CtldStepDescription");
            }
        }
        public string NumFastenersRequired
        {
            get
            {
                return numFastenersRequired;
            }
            set
            {
                numFastenersRequired = value;
                OnPropertyChanged("numFastenersRequired");
            }
        }

        public string ImageFilePath
        {
            get
            {
                return imageFilePath;
            }
            set
            {
                imageFilePath = value;
                OnPropertyChanged("imageFilePath");
            }
        }

        public string LowTorque
        {
            get
            {
                return lowTorque;
            }
            set
            {
                lowTorque = value;
                OnPropertyChanged("LowTorque");

            }
        }

        public string FNA
        {
            get
            {
                return fna;
            }
            set
            {
                fna = value;
                OnPropertyChanged("FNA");

            }
        }
        public string HighTorque
        {
            get
            {
                return highTorque;
            }
            set
            {
                highTorque = value;
                OnPropertyChanged("HighTorque");

            }
        }
        public string TargetTorque
        {
            get
            {
                return targetTorque;
            }
            set
            {
                targetTorque = value;
                OnPropertyChanged("TargetTorque");

            }
        }

        public string HighAngle
        {
            get
            {
                return highAngle;
            }
            set
            {
                highAngle = value;
                OnPropertyChanged("HighAngle");

            }
        }
        public string TargetAngle
        {
            get
            {
                return targetAngle;
            }
            set
            {
                targetAngle = value;
                OnPropertyChanged("TargetAngle");

            }
        }

        public string LowAngle
        {
            get
            {
                return lowAngle;
            }
            set
            {
                lowAngle = value;
                OnPropertyChanged("LowAngle");

            }
        }

        //public string LowTorque
        //{
        //    get
        //    {
        //        return lowTorque;
        //    }
        //    set
        //    {
        //        lowTorque = value;
        //        OnPropertyChanged("LowTorque");

        //    }
        //}
        //public string ThreshholdTorque
        //{
        //    get
        //    {
        //        return threshholdTorque;
        //    }
        //    set
        //    {
        //        threshholdTorque = value;
        //        OnPropertyChanged("ThreshholdTorque");

        //    }
        //}

        public string CtrlRefTorque
        {
            get
            {
                return ctrlRefTorque;
            }
            set
            {
                ctrlRefTorque = value;
                OnPropertyChanged("CtrlRefTorque");

            }
        }

        public string DownShiftSpeed
        {
            get
            {
                return downShiftSpeed;
            }
            set
            {
                downShiftSpeed = value;
                OnPropertyChanged("DownShiftSpeed");

            }
        }

        public string DownShiftTorque
        {
            get
            {
                return downShiftTorque;
            }
            set
            {
                downShiftTorque = value;
                OnPropertyChanged("DownShiftTorque");

            }
        }

        public string RundownSpeed
        {
            get
            {
                return rundownSpeed;
            }
            set
            {
                rundownSpeed = value;
                OnPropertyChanged("RundownSpeed");

            }
        }

        public string PreFastThresholdTq
        {
            get
            {
                return preFastThresholdTq;
            }
            set
            {
                preFastThresholdTq = value;
                OnPropertyChanged("PreFastThresholdTq");

            }
        }

        public string TorqueUnit
        {
            get
            {
                return torqueUnit;
            }
            set
            {
                torqueUnit = value;
                OnPropertyChanged("TorqueUnit");
            }
        }

        public ObservableCollection<string> TorqueUnits
        {
            get
            {
                return torqueUnits;
            }
            set
            {
                torqueUnits = value;
                OnPropertyChanged("TorqueUnits");

            }
        }

        public bool AngleEnabled
        {
            get
            {
                return angleEnabled;
            }
            set
            {
                angleEnabled = value;
                OnPropertyChanged("AngleEnabled");
                OnPropertyChanged("AngleVisibility");

            }
        }

        public object AngleVisibility
        {
            get
            {
                return angleEnabled? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public bool LeftHandTightening
        {
            get
            {
                return leftHandTightening;
            }
            set
            {
                leftHandTightening = value;
                OnPropertyChanged("LeftHandTightening");

            }
        }

        private EditSequenceDataModel()
        {
            vehicleLabel = "Building";
            modelYearLabel = "";
            buildTypeLabel = "Asset Tag";
            areaLabel = "Equipment Type";
            equipmentLabel = "Equipment";
            descriptionLabel = "Description";

            editStepTable = new ObservableCollection<DS7TrqCartWpf.TableModel>();
            torqueUnits = new ObservableCollection<string>();
        }

        static EditSequenceDataModel model;
        public static EditSequenceDataModel GetInstance()
        {
            if (model == null)
            {
                model = new EditSequenceDataModel();
            }

            return model;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class TableModel
    {
        public string Step { get; set; }
        public string StepId { get; set; }
        public string Fastener { get; set; }
        public string Description { get; set; }
    }
}
