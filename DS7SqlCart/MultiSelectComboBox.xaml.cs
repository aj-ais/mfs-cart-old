using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DS7TrqCartSql
{
    public partial class MultiSelectComboBox : UserControl
    {
        // ItemsSource Dependency Property
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(MultiSelectComboBox), new PropertyMetadata(default(IEnumerable), OnItemsSourceChanged));

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (MultiSelectComboBox)d;
            control.ItemList.ItemsSource = control.ItemsSource;
        }


        // SelectedItems Dependency Property
        public static readonly DependencyProperty SelectedItemsProperty =
            DependencyProperty.Register("SelectedItems", typeof(IList), typeof(MultiSelectComboBox), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public IList SelectedItems
        {
            get { return (IList)GetValue(SelectedItemsProperty); }
            set { SetValue(SelectedItemsProperty, value); }
        }

        public MultiSelectComboBox()
        {
            InitializeComponent();
        }

        private void ToggleList_Click(object sender, RoutedEventArgs e)
        {
            if (ItemPopup.IsOpen)
            {
                // If the Popup is open, close it and set the button text to "Open".
                ItemPopup.IsOpen = false;
                ToggleList.Content = "Open";
            }
            else
            {
                // Otherwise, open the Popup and set the button text to "Close".
                ItemPopup.IsOpen = true;
                ToggleList.Content = "Close";
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (SelectedItems != null)
            {
                foreach (var item in SelectedItems)
                {
                    ItemList.SelectedItems.Add(item);
                }
            }
        }

        private void ItemPopup_Opened(object sender, EventArgs e)
        {
            ItemList.Focus();
        }

        private void ItemList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemList.SelectedItems.Count == 0 && e.RemovedItems.Count > 0)
            {
                // Re-select the last deselected item
                object lastDeselectedItem = e.RemovedItems[0];
                ItemList.SelectedItems.Add(lastDeselectedItem);
            }

            // Create a new list or ObservableCollection to hold the selected items
            var selectedItemsList = new ObservableCollection<object>();
            foreach (var item in ItemList.SelectedItems)
            {
                selectedItemsList.Add(item);
            }

            SelectedItems = ItemList.SelectedItems;
        }

    }
}
