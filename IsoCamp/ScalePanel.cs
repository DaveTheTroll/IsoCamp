using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace IsoCamp
{
    public abstract class ScalePanel : Panel
    {
        public ScalePanel()
        {
            PaddingFraction = 0.05f;
            DoubleBuffered = true;
        }

        #region Scale
        float zoom = 1;
        float newZoom = 1;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float Zoom  // screens per unit
        {
            get => zoom;
            set
            {
                newZoom = value;
                if (newZoom > 1 / 100.0f)
                    newZoom = 1 / 100.0f;
                else if (newZoom < 1 / 100000.0f)
                    newZoom = 1 / 100000.0f;
                ReRender();
            }
        }

        public float ViewScale => Math.Min(renderWidth, renderHeight) * Zoom;   // pixels per unit

        PointF offset = new PointF();
        PointF newOffset = new PointF();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public PointF Offset // units
        {
            get => offset;
            set
            {
                newOffset = value;
                ReRender();
            }
        }

        public abstract RectangleF ContentLimits { get; }
        [DefaultValue(0.05f)]
        public float PaddingFraction { get; set; }
        public void ScaleToAll()
        {
            RectangleF limits = ContentLimits;
            limits = ScaleToRectangle(limits);
        }
        public RectangleF ScaleToRectangle(RectangleF rc)
        {
            if (rc.IsEmpty)
            {
                rc = new RectangleF(-10000, -10000, 20000, 20000);
            }
            rc.Inflate(PaddingFraction * rc.Width, PaddingFraction * rc.Height);
            Zoom = 1 / Math.Max(rc.Width, rc.Height);
            Offset = new PointF((rc.Left + rc.Right) / 2, (rc.Top + rc.Bottom) / 2);
            return rc;
        }
        #endregion

        #region Object Sizes
        public float PixelXToUnit(float x) => (x - renderWidth / 2) / ViewScale + Offset.X;
        public float PixelYToUnit(float y) => -(y - renderHeight / 2) / ViewScale + Offset.Y;
        public PointF PixelsToUnits(Point p) => new PointF(PixelXToUnit(p.X), PixelYToUnit(p.Y));
        public float UnitXToPixel(float x) => renderWidth / 2 + (x - offset.X) * ViewScale;
        public float UnitYToPixel(float y) => renderHeight / 2 - (y - offset.Y) * ViewScale;
        public PointF UnitToPixel(PointF p) => new PointF(UnitXToPixel(p.X), UnitYToPixel(p.Y));

        public RectangleF CirclePixelR(float x, float y, float radius) => new RectangleF(UnitXToPixel(x) - radius, UnitYToPixel(y) - radius, 2 * radius, 2 * radius);
        public RectangleF Circle(float x, float y, float radius) => CirclePixelR(x, y, radius * ViewScale);
        #endregion

        #region Mouse Interaction
        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            ScaleToAll();
        }
        bool dragging = false;
        PointF offsetStart;
        Point dragStart;
        protected bool Dragging => dragging;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if ((e.Button | MouseButtons.Left) == MouseButtons.Left)
            {
                dragging = true;
                dragStart = e.Location;
                offsetStart = Offset;
            }
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if ((e.Button | MouseButtons.Left) == MouseButtons.Left)
            {
                dragging = false;
                ReRender();
            }
        }

        public event Action<ScalePanel, MouseEventArgs, PointF>? MapMouseMove;
        public event Action<ScalePanel, MouseEventArgs, PointF>? MapClick;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                int dX = e.Location.X - dragStart.X;
                int dY = e.Location.Y - dragStart.Y;
                Offset = new PointF(offsetStart.X - dX / ViewScale, offsetStart.Y + dY / ViewScale);

                ReRender();
            }
            MapMouseMove?.Invoke(this, e, PixelsToUnits(e.Location));
        }
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            MapClick?.Invoke(this, e, PixelsToUnits(e.Location));
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            float factor = (float)Math.Pow(0.9f, -e.Delta / 200.0);
            int s = Math.Min(Width, Height);
            newZoom *= factor;
            newOffset = new PointF(
                            newOffset.X + (e.X - Width / 2) * (factor - 1) / (newZoom * s),
                            newOffset.Y - (e.Y - Height / 2) * (factor - 1) / (newZoom * s));
            ReRender();
        }
        #endregion

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            ReRender();
        }

        #region Rendering
        protected virtual void Render(Graphics g)
        {
        }
        #endregion

        #region Render Thread
        protected override void OnPaint(PaintEventArgs e)
        {
            if (renderThread == null)
            {
                StartRenderThread();
            }
            base.OnPaint(e);
            if (panelImage != null)
            {
                e.Graphics.DrawImage(panelImage, 0, 0);
            }
        }

        public void ReRender()
        {
            rerender.Set();
        }
        AutoResetEvent rerender = new AutoResetEvent(true);
        Thread? renderThread;
        Image? panelImage;
        void StartRenderThread()
        {
            renderThread = new Thread(new ThreadStart(RenderThread));
            renderThread.Priority = ThreadPriority.Lowest;
            renderThread.IsBackground = true;
            renderThread.Start();
        }

        protected int renderWidth, renderHeight;

        protected virtual void UpdateRenderParams()
        {
            zoom = newZoom;
            offset = newOffset;
            renderWidth = Width;
            renderHeight = Height;
        }
        void RenderThread()
        {
            while (true)
            {
                rerender.WaitOne();
                UpdateRenderParams();
                if (renderWidth > 0 && renderHeight > 0)
                {
                    Bitmap bmp = new Bitmap(renderWidth, renderHeight);
                    Graphics g = Graphics.FromImage(bmp);
                    Render(g);
                    panelImage = bmp;
                    Invalidate();
                }
            }
        }
        #endregion
    }
}
