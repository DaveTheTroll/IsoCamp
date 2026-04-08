using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace IsoCamp
{
    public class IsoMap : ScalePanel
    {
        Camp camp;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Camp Camp
        {
            get => camp;
            set
            {
                camp = value;
                ReRender();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public List<int> ActiveLayers { get; } = new List<int>();

        public override RectangleF ContentLimits => new RectangleF(0, 0, 100, 100);

        protected override void Render(Graphics g)
        {
            base.Render(g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            Point loc = new Point(0, 0);
            float maxWidth = 0;
            foreach (int layer in ActiveLayers)
            {
                foreach (Tent tent in camp.TentsByLayer(1, layer))
                {
                    string code = tent.GetFullCode(camp);
                    SizeF sz = TextRenderer.MeasureText(code, Font);
                    if (sz.Width > maxWidth) maxWidth = sz.Width;
                    //g.DrawString(code, Font, Brushes.Black, loc);
                    TextRenderer.DrawText(g, code, Font, loc, Color.Black);
                    
                    loc.Y += (int)sz.Height+1;
                    if (loc.Y + sz.Height > Height)
                    {
                        loc.Y = 0;
                        loc.X += (int)maxWidth + 1;
                        maxWidth = 0;
                    }
                }
            }
        }
    }
}
