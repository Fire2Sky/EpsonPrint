using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using com.epson.label.driver;

namespace SampleProgram
{
    /// <summary>
    /// This is the class of PringDlg.
    /// </summary>
    public partial class PrintDlg : Form
    {
        #region Fields

        private String _devName;
        private String _portName;
        private bool _isENSInitialize = true;

        #endregion

        #region Constructors/Destructors

        /// <summary>
        /// This is the constructor of PrintDlg.
        /// </summary>
        /// <param name="devName">Device name of the selected printer.</param>
        /// <param name="portName">Port name of the selected printer.</param>
        public PrintDlg(String devName, String portName)
        {
            InitializeComponent();

            _devName = devName;
            _portName = portName;
        }

        #endregion

        #region Event handler

        /// <summary>
        /// This is the event handler that load PrintDlg.
        /// </summary>
        private void PrintDlg_Load(object sender, EventArgs e)
        {
            try
            {
                this.CopiesNumericUpDown.Value = 1;
            }
            catch (Exception)
            {
                // Error handling.
                ExceptionClose();
            }
        }

        /// <summary>
        /// This is the event handler that implement PrintButton action.
        /// Get printer status and implements printing action.
        /// </summary> 
        private void PrintButton_Click(object sender, EventArgs e)
        {
            ENSControl obj = ENSControl.GetInstance();
            try
            {
                try
                {
                    obj.Initialize(_devName, _portName);
                }
                catch (DllNotFoundException)
                {
                    _isENSInitialize = false;
                    MessageString.GetSystemError((int)MessageString.STATE_ENS_DLL_NOT_FOUND);
                }

                if (_isENSInitialize == true)
                {
                    StatusCode sc = obj.GetStatusInformation();
                    ErrorCode ec = obj.GetErrorInformation();
                    WARNING_INFO  wc = obj.GetWarningInformation();
                    if (MessageString.GetPrinterStatusError(sc, ec, wc) == false)
                    {
                        return;
                    }
                }

                Print print = new Print(_devName, _portName, (int)CopiesNumericUpDown.Value);
                print.DoPrinting();
            }
            catch (ENSException ex)
            {
                MessageString.GetSDKError((int)ex.ErrCode, MessageString.STATE_ENS_ERROR);
            }
            catch (Exception)
            {
                // Error handling.
                ExceptionClose();
            }
            finally
            {
                ENSClose();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// This is the method that close PrintDlg.
        /// </summary>
        private void ENSClose()
        {
            if (_isENSInitialize == true)
            {
                try
                {
                    ENSControl.GetInstance().Release();
                }
                catch (ENSException ex)
                {
                    MessageString.GetSDKError((int)ex.ErrCode, MessageString.STATE_ENS_ERROR);
                }
                catch (Exception)
                {
                    // Error handling.
                    this.Close();
                    this.Dispose();
                    Environment.Exit(0);
                }
            }
            this.Close();
            this.Dispose();
        }

        /// <summary>
        /// This is the method that close application.
        /// </summary>
        private void ExceptionClose()
        {
            ENSClose();           
            Environment.Exit(0);
        }

        #endregion
    }
}
