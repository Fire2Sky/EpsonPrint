using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.IO;

namespace SampleProgram
{
    class Print
    {
        #region Fields

        private PrintDocument _pdPrint;
        private int _pageNumber = 0;
        private int _totalPrintPage = 0;
        private bool _exceptionFlag = false;

        #endregion

        #region Event handler

        private void PD_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                if (e != null)
                {
                    PD_PrintPage_DrawLogo(e);
                    PD_PrintPage_DrawImage(e);
                    PD_PrintPage_DrawBarcode(e);
                    PD_PrintPage_DrawPageCount(e);
                    PD_PrintPage_DrawRectangle(e);
                    PD_PrintPage_Close(e);
                }
            }
            catch (Exception)
            {
                // Error handling.
                e.HasMorePages = false;
                e.Cancel = true;
                _exceptionFlag = true;
            }
        }

        #endregion

        #region Methods

        public Print(String devName, String portName, int totalPrintPage)
        {
            try
            {
                // Create the PrintDocumentObject.
                _pdPrint = new PrintDocument();

                // Add the PrintPageEventHandler.
                _pdPrint.PrintPage += new PrintPageEventHandler(PD_PrintPage);

                // Set the using Printer.
                _pdPrint.PrinterSettings.PrinterName = devName;
                _pdPrint.DocumentName = "Test Print";

                _totalPrintPage = totalPrintPage;        
                
                return;
            }
            catch
            {
                // Error handling.
                throw;
            }
        }

        public void DoPrinting()
        {
            try
            {                
                // Start the print.
                _pdPrint.Print();
                if(_exceptionFlag == true)
                {
                    throw new Exception();
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private void PD_PrintPage_DrawLogo(PrintPageEventArgs e)
        {
            try
            {
                // Set page unit.
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                // Set draw area.
                Rectangle r = new Rectangle(0, 0, 100, 20);
                String strLogo = "Sneaker";
                using (Font f = new Font("Arial", 45, FontStyle.Bold))
                using (Pen p = new Pen(Color.White))
                using (Brush b = new SolidBrush(Color.White))
                {
                    // Fill background color.
                    e.Graphics.FillRectangle(Brushes.Red, r);

                    // Draw string.
                    e.Graphics.DrawString(strLogo, f, Brushes.White, PD_GetCenterPosition(e.Graphics, strLogo, f, r));
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private void PD_PrintPage_DrawImage(PrintPageEventArgs e)
        {
            try
            {
                // Set page unit.
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                // Set draw area.
                Rectangle r = new Rectangle(0, 20, 100, 78);

                // The image is saved in the same location as the SampleProgram.exe.
                String currentDirectryPath = Directory.GetCurrentDirectory();
                String imageFileName = "illust.tif";

                String imageFilePath = Path.Combine(currentDirectryPath, imageFileName);

                using (FileStream fs = new FileStream(imageFilePath, FileMode.Open, FileAccess.Read))
                using (Image img = Image.FromStream(fs))
                {
                    // Draw image.
                    e.Graphics.DrawImage(img, 0, 20, 100, 78);
                }
            }
            catch (Exception)
            {
                // Error handling.
                MessageString.GetSystemError((int)MessageString.STATE_DRAWIMAGE_ERROR);
            }
        }

        private void PD_PrintPage_DrawBarcode(PrintPageEventArgs e)
        {
            try
            {
                 // Set page unit.
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                // Set draw area.
                Rectangle r = new Rectangle(0, 98, 100, 20);

                // Select the barcode font that set in the printer driver.
                using (Font f = new Font("Courier New", 57))
                {
                    // Draw string.Fixed value of 20mm from the left edge.
                    e.Graphics.DrawString("*123456*", f, Brushes.Black, 20, 100);
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private void PD_PrintPage_DrawPageCount(PrintPageEventArgs e)
        {
            try
            {
                // Set page unit.
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                // Set draw area.
                Rectangle r = new Rectangle(0, 118, 100, 12);

                // Set page count.
                _pageNumber++;

                using (Font f = new Font("Arial", 20, GraphicsUnit.Point))
                {
                    // Draw page count.
                    String strPageCount = String.Format("{0} / {1}", _pageNumber, _totalPrintPage);
                    e.Graphics.DrawString(strPageCount, f, Brushes.Black, PD_GetCenterPosition(e.Graphics, strPageCount, f, r)); 
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private void PD_PrintPage_DrawRectangle(PrintPageEventArgs e)
        {
            try
            {
                using (Pen p = new Pen(Color.Black))
                {
                    // Set page unit.
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                    // Set pen width.
                    p.Width = 1;

                    // Draw rectangle.
                    e.Graphics.DrawRectangle(p, new Rectangle(0, 0, 100, 20));
                    e.Graphics.DrawRectangle(p, new Rectangle(0, 20, 100, 78));
                    e.Graphics.DrawRectangle(p, new Rectangle(0, 98, 100, 20));
                    e.Graphics.DrawRectangle(p, new Rectangle(0, 118, 100, 12));
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private void PD_PrintPage_Close(PrintPageEventArgs e)
        {
            try
            {
                // Check final page.
                if (_pageNumber < _totalPrintPage)
                {
                    e.HasMorePages = true;
                }
                else
                {
                    e.HasMorePages = false;
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        private Point PD_GetCenterPosition(Graphics g, String str, Font f, Rectangle r)
        {
            try
            {
                int xPos = 0, yPos = 0;
                using (StringFormat sf = new StringFormat())
                {
                    // Get String Drawing Size.
                    SizeF size = g.MeasureString(str, f, r.Width, sf);

                    // Center Position Calculated.
                    xPos = (int)(((r.Width - size.Width) / 2) + r.Left);
                    yPos = (int)(((r.Height - size.Height) / 2) + r.Top);
                    return new Point(xPos, yPos);
                }
            }
            catch (Exception)
            {
                // Error handling.
                throw;
            }
        }

        #endregion
    }
}
