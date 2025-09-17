using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SampleProgram
{
    /// <summary>
    /// This is the main dialog class of application.
    /// </summary>
    public partial class  SampleAppDlg : Form
    {
        #region Fields

        private List<PRINTER_INFO> _printerInfoList;

        #endregion

        #region Constructors/Destructors

        public SampleAppDlg()
        {
            InitializeComponent();
        }

        #endregion

        #region Event handler

        /// <summary>
        /// This is the event handler that load SampleAppDlg. 
        /// </summary>
        private void SampleAppDlg_Load(object sender, EventArgs e)
        {
            _printerInfoList = SelectPrinterInfo.GetPrinterInfoList();

            if (_printerInfoList.Count == 0)
            {
                MessageString.GetSystemError(MessageString.STATE_DRIVER_NOT_FOUND);
                this.Close();
                this.Dispose();
                return;
            }
            else
            {
                PrinterInfoComboBox.Items.Clear();

                foreach (PRINTER_INFO printerInfo in _printerInfoList)
                {
                    PrinterInfoComboBox.Items.Add(printerInfo.devName);
                    this.Controls.Add(PrinterInfoComboBox);
                }
                PrinterInfoComboBox.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// This is the event handler that implement PrinterInfoComboBox change action.
        /// </summary>
        private void PrinterInfoComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            int index = PrinterInfoComboBox.SelectedIndex;
            if (_printerInfoList[index].devName.StartsWith("EPSON CW-C65") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C60") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C40") ||
                (_printerInfoList[index].devName == "EPSON TM-C3500 Ver2") ||
                (_printerInfoList[index].devName == "EPSON TM-C3510 Ver2") ||
                (_printerInfoList[index].devName == "EPSON TM-C3520 Ver2"))
            {
                Step3Button.Enabled = false;
            }
            else
            {
                Step3Button.Enabled = true;
            }


        }

        /// <summary>
        /// This is the event handler that implement Step2Button action.
        /// Open the window of AddMediaLayoutDlg.
        /// </summary>
        private void Step2Button_Click(object sender, EventArgs e)
        {
            int index = PrinterInfoComboBox.SelectedIndex;
            if (_printerInfoList[index].devName.StartsWith("EPSON CW-C65") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C60") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C40"))
            {
                AddMediaLayoutDlg4 addMediaLayoutDlg4 = new AddMediaLayoutDlg4(_printerInfoList[index].devName, _printerInfoList[index].portName);
                addMediaLayoutDlg4.ShowDialog(this);
            }
            else if ((_printerInfoList[index].devName == "EPSON TM-C3500 Ver2") ||
                     (_printerInfoList[index].devName == "EPSON TM-C3510 Ver2") ||
                     (_printerInfoList[index].devName == "EPSON TM-C3520 Ver2"))
            {
                AddMediaLayoutDlg3 addMediaLayoutDlg3 = new AddMediaLayoutDlg3(_printerInfoList[index].devName, _printerInfoList[index].portName);
                addMediaLayoutDlg3.ShowDialog(this);
            }
            else
            {
                AddMediaLayoutDlg addMediaLayoutDlg = new AddMediaLayoutDlg(_printerInfoList[index].devName, _printerInfoList[index].portName);
                addMediaLayoutDlg.ShowDialog(this);
            }
        }

        /// <summary>
        /// This is the event handler that implement Step3Button action.
        /// Open the window of SetRollPaperDlg.
        /// </summary>
        private void Step3Button_Click(object sender, EventArgs e)
        {
            int index = PrinterInfoComboBox.SelectedIndex;
            if (_printerInfoList[index].devName.StartsWith("EPSON CW-C65") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C60") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C40") ||
                (_printerInfoList[index].devName == "EPSON TM-C3500 Ver2") ||
                (_printerInfoList[index].devName == "EPSON TM-C3510 Ver2") ||
                (_printerInfoList[index].devName == "EPSON TM-C3520 Ver2"))
            {
                //The Step3Button action is not supported.
            }
            else
            {
                SetRollPaperDlg setRollPaperDlg = new SetRollPaperDlg(_printerInfoList[index].devName, _printerInfoList[index].portName);
                setRollPaperDlg.ShowDialog(this);
            }
        }

        /// <summary>
        /// This is the event handler that implement Step4Button action.
        /// Open the window of PrintSettingsDlg.
        /// </summary>
        private void Step4Button_Click(object sender, EventArgs e)
        {
            int index = PrinterInfoComboBox.SelectedIndex;
            if (_printerInfoList[index].devName.StartsWith("EPSON CW-C65") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C60") ||
                _printerInfoList[index].devName.StartsWith("EPSON CW-C40"))
            {
                PrintSettingsDlg4 printSettingsDlg = new PrintSettingsDlg4(_printerInfoList[index].devName, _printerInfoList[index].portName);
                printSettingsDlg.ShowDialog(this);
            }
            else if ((_printerInfoList[index].devName == "EPSON TM-C3500 Ver2") ||
                     (_printerInfoList[index].devName == "EPSON TM-C3510 Ver2") ||
                     (_printerInfoList[index].devName == "EPSON TM-C3520 Ver2"))
            {
                PrintSettingsDlg3 printSettingsDlg = new PrintSettingsDlg3(_printerInfoList[index].devName, _printerInfoList[index].portName);
                printSettingsDlg.ShowDialog(this);
            }
            else
            {
                PrintSettingsDlg printSettingsDlg = new PrintSettingsDlg(_printerInfoList[index].devName, _printerInfoList[index].portName);
                printSettingsDlg.ShowDialog(this);
            }
        }

        /// <summary>
        /// This is the event handler that implement Step5Button action.
        /// Open the window of PrintDlg.
        /// </summary>
        private void Step5Button_Click(object sender, EventArgs e)
        {
            int index = PrinterInfoComboBox.SelectedIndex;
            PrintDlg printDlg = new PrintDlg(_printerInfoList[index].devName, _printerInfoList[index].portName);
            printDlg.ShowDialog(this);
        }

        /// <summary>
        /// This is the event handler that implement ExitButton action.
        /// Close the window of SampleAppDlg.
        /// </summary>
        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
