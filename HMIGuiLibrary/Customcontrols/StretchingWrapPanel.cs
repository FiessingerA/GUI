using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {
    public class StretchingWrapPanel : Panel {
        public HorizontalAlignment HorizontalContentAlignment {
            get { return (HorizontalAlignment)GetValue(HorizontalContentAlignmentProperty); }
            set { SetValue(HorizontalContentAlignmentProperty, value); }
        }

        public static readonly DependencyProperty HorizontalContentAlignmentProperty = DependencyProperty.Register(nameof(HorizontalContentAlignment), typeof(HorizontalAlignment), typeof(StretchingWrapPanel), new FrameworkPropertyMetadata(HorizontalAlignment.Left, FrameworkPropertyMetadataOptions.AffectsArrange));

        protected override Size MeasureOverride(Size constraint) {
            Size current_row_size = new Size();
            Size panel_size = new Size();

            UIElementCollection children = InternalChildren;

            for (var i = 0; i < children.Count; i++) {
                UIElement child = children[i];

                // flow passes its own constraint to children
                child.Measure(constraint);
                Size sz = child.DesiredSize;

                if (current_row_size.Width + sz.Width > constraint.Width) { // need to switch to another line
                    panel_size.Width = Math.Max(current_row_size.Width, panel_size.Width);
                    panel_size.Height += current_row_size.Height;
                    current_row_size = sz;

                    if (sz.Width > constraint.Width) { // if the element is wider then the constraint - give it a separate line
                        panel_size.Width = Math.Max(sz.Width, panel_size.Width);
                        panel_size.Height += sz.Height;
                        current_row_size = new Size();
                    }
                } else { // continue to add to the line
                    current_row_size.Width += sz.Width;
                    current_row_size.Height = Math.Max(sz.Height, current_row_size.Height);
                }
            }

            // the last line size, if any need to be added
            panel_size.Width = Math.Max(current_row_size.Width, panel_size.Width);
            panel_size.Height += current_row_size.Height;

            return panel_size;
        }

        protected override Size ArrangeOverride(Size arrange_bounds) {
            int first_in_row = 0;
            var current_row_size = new Size();
            double accumulated_height = 0D;
            UIElementCollection children = InternalChildren;

            for (int i = 0; i < children.Count; i++) {
                Size desired_size = children[i].DesiredSize;

                if (current_row_size.Width + desired_size.Width > arrange_bounds.Width) { // need to switch to another line
                    ArrangeRow(accumulated_height, current_row_size, arrange_bounds.Width, first_in_row, i);

                    accumulated_height += current_row_size.Height;
                    current_row_size = desired_size;

                    if (desired_size.Width > arrange_bounds.Width || children[i] is FrameworkElement element && element.HorizontalAlignment == HorizontalAlignment.Stretch) {
                        // the element is wider then the constraint or it stretches - give it a separate line
                        ArrangeRow(accumulated_height, desired_size, arrange_bounds.Width, i, ++i);
                        accumulated_height += desired_size.Height;
                        current_row_size = new Size();
                    }
                    first_in_row = i;
                } else { // continue to add to the line
                    current_row_size.Width += desired_size.Width;
                    current_row_size.Height = Math.Max(desired_size.Height, current_row_size.Height);
                }
            }

            if (first_in_row < children.Count) {
                ArrangeRow(accumulated_height, current_row_size, arrange_bounds.Width, first_in_row, children.Count);
            }

            return arrange_bounds;
        }

        private void ArrangeRow(double y, Size row_size, double bounds_width, int start, int end) {
            UIElementCollection children = InternalChildren;

            double x = 0D;
            if (HorizontalContentAlignment == HorizontalAlignment.Center) {
                x = (bounds_width - row_size.Width) / 2;
            } else if (HorizontalContentAlignment == HorizontalAlignment.Right) {
                x = bounds_width - row_size.Width;
            }

            List<UIElement> stretch_children = new List<UIElement>();
            for (int i = start; i < end; i++) {
                var child = children[i];
                if (child is FrameworkElement element && element.HorizontalAlignment == HorizontalAlignment.Stretch) {
                    if (element is ListBoxItem lbi) lbi.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    stretch_children.Add(child);
                }
            }            

            double space_available_for_stretch_children = bounds_width - row_size.Width;
            double space_available_per_stretch_child = 0D;
            if (stretch_children.Count > 0) {
                x = 0; // all available space will be filled so start at 0
                space_available_per_stretch_child = space_available_for_stretch_children / stretch_children.Count;
                space_available_per_stretch_child = space_available_per_stretch_child >= 0 ? space_available_per_stretch_child : 0;
            }

            for (int i = start; i < end; i++) {
                UIElement child = children[i];
                double item_width;
                if (stretch_children.Contains(child)) {
                    item_width = child.DesiredSize.Width + space_available_per_stretch_child;
                } else {
                    item_width = child.DesiredSize.Width;
                }

                child.Arrange(new Rect(x, y, item_width, row_size.Height));
                x += item_width;
            }
        }
    }
}
