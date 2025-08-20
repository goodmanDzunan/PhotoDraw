using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.AxHost;

namespace DrawLinesVersion2
{
    public partial class CfrmDraw : Form
    {
        private ColorDialog colorDialog;

        private Stack<Bitmap> undo = new Stack<Bitmap>();
        private Stack<Bitmap> redo = new Stack<Bitmap>();

        //Bitmap is what you draw on when you use graphics.
        private Bitmap originalImage;
        private Bitmap drawingImage;
        private bool isDrawing = false;
        private Point startPoint;
        private Point currentPoint;
        private Color selectedColor = Color.Blue;

        public CfrmDraw()
        {
            InitializeComponent();
        }

        private void pboxImage_MouseDown(object sender, MouseEventArgs e)
        {
            //check if an image is loaded
            //store starting point


            if(pboxImage.Image == null)
            {
                MessageBox.Show("Please load an image first before drawing.", "NO IMAGE LOADED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isDrawing = true;

            //scaling to match image (sizeMode set to stretched)
            startPoint = TranslatePointToImage(e.Location);
            currentPoint = startPoint;
        }

        private void pboxImage_MouseMove(object sender, MouseEventArgs e)
        {
            //when the mouse is moving
            //keep udating the current mouse point

            if (isDrawing)
            {
                currentPoint = TranslatePointToImage(e.Location);

                //triggers redraw for real-time line(the dashed preview line)
                pboxImage.Invalidate();
            }
            
        }

        private void pboxImage_MouseUp(object sender, MouseEventArgs e)
        {
            //when the user releases the mouse

            if (isDrawing)
            {
                //must stop drawing
                isDrawing = false;

                //match mouse coordinates to image scale
                currentPoint = TranslatePointToImage(e.Location);

                //save to undo
                undo.Push(new Bitmap(drawingImage));
                redo.Clear();
                UpdateUndoRedoButtons();
                
                //draw the line on the image

                using(Graphics g = Graphics.FromImage(drawingImage)) //uses object temp
                {
                    using (Pen pen = new Pen(selectedColor, 2))
                    {
                        g.DrawLine(pen, startPoint, currentPoint);
                    }

                }

            }
            pboxImage.Image = new Bitmap(drawingImage);
        }

        private void pboxImage_Paint(object sender, PaintEventArgs e)
        {
            //called automatically when the picture box needs to be drawn.
            //visual feedback while drawing


            if (isDrawing)
            {
                //coordinates scaling to match the picture box size
                float scaleX = (float)pboxImage.Width / pboxImage.Image.Width;
                float scaleY = (float)pboxImage.Height / pboxImage.Image.Height;

                Point displayStart = new Point((int)(startPoint.X * scaleX), (int)(startPoint.Y * scaleY));
                Point displayCurrent = new Point((int)(currentPoint.X * scaleX), (int)(currentPoint.Y * scaleY));

                //drawing dashed line
                using (Pen pen = new Pen(selectedColor, 2) { DashStyle = DashStyle.Dash })
                {
                    e.Graphics.DrawLine(pen, displayStart, displayCurrent);
                }
            }
        }
        

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            //to starts newly with a new image
            //opens a file dialog to choose an image


            //confirming with the user if they want to override existing image
            if(pboxImage.Image != null)
            {
                DialogResult result = MessageBox.Show("Loading a new image will remove all current drawings. \nDo" +
                    " you wish to continue?", "CONFIRM IMAGE OVERRIDE", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if(result != DialogResult.Yes)
                {
                    return; 
                }
            }

            //filtering images based on image extenstions
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png"
            };

            //Loads image into original and draw image
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                //original image file
                originalImage = new Bitmap(ofd.FileName);

                //copy of the original file
                drawingImage = new Bitmap(originalImage);

                //sets image inside the picture box to show image copy
                pboxImage.Image= drawingImage;

                undo.Clear();
                redo.Clear();
                UpdateUndoRedoButtons();
            }
            label1.Visible = false;

        }

        private void btnSelectColor_Click(object sender, EventArgs e)
        {
            //enable a user to pick a color to draw

            colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                selectedColor = colorDialog.Color;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //to close programe

            this.Close();
        }

        private Point TranslatePointToImage(Point pt)
        {
            //to scale the drawing field to match with the image (sizeMode = stretched)

            if (pboxImage.Image == null)
                return pt;

            float scaleX = (float)pboxImage.Image.Width / pboxImage.Width;
            float scaleY = (float)pboxImage.Image.Height / pboxImage.Height;

            int x = (int)(pt.X * scaleX);
            int y = (int)(pt.Y * scaleY);

            return new Point(x, y);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            //to enable the user to undo drawings
            
            if (undo.Count > 0)
            {
                //save current state to redo
                redo.Push(new Bitmap(drawingImage)); 
                drawingImage = undo.Pop();
                pboxImage.Image = new Bitmap(drawingImage);
                UpdateUndoRedoButtons();
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            //to enable the user to redo drawings

            if (redo.Count > 0)
            {
                //save current state to undo
                undo.Push(new Bitmap(drawingImage));
                drawingImage = redo.Pop();
                pboxImage.Image= new Bitmap(drawingImage);
                UpdateUndoRedoButtons();
            }
        }
        private void UpdateUndoRedoButtons()
        {
            //to update the redo and undo buttons to disable or enable

            btnUndo.Enabled = undo.Count > 0;
            btnRedo.Enabled = redo.Count > 0;
        }

    }
}
