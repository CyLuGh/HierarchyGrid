using System.Windows;
using HierarchyGrid.Definitions;

namespace HierarchyGrid
{
    public partial class Grid
    {
        public double DefaultColumnWidth
        {
            get { return (double)GetValue(DefaultColumnWidthProperty); }
            set { SetValue(DefaultColumnWidthProperty, value); }
        }

        public static readonly DependencyProperty DefaultColumnWidthProperty =
            DependencyProperty.Register(
                nameof(DefaultColumnWidth),
                typeof(double),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_COLUMN_WIDTH)
            );

        public double DefaultRowHeight
        {
            get { return (double)GetValue(DefaultRowHeightProperty); }
            set { SetValue(DefaultRowHeightProperty, value); }
        }

        public static readonly DependencyProperty DefaultRowHeightProperty =
            DependencyProperty.Register(
                nameof(DefaultRowHeight),
                typeof(double),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_ROW_HEIGHT)
            );

        public double DefaultHeaderWidth
        {
            get { return (double)GetValue(DefaultHeaderWidthProperty); }
            set { SetValue(DefaultHeaderWidthProperty, value); }
        }

        public static readonly DependencyProperty DefaultHeaderWidthProperty =
            DependencyProperty.Register(
                nameof(DefaultHeaderWidth),
                typeof(double),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_HEADER_WIDTH)
            );

        public double DefaultHeaderHeight
        {
            get { return (double)GetValue(DefaultHeaderHeightProperty); }
            set { SetValue(DefaultHeaderHeightProperty, value); }
        }

        public static readonly DependencyProperty DefaultHeaderHeightProperty =
            DependencyProperty.Register(
                nameof(DefaultHeaderHeight),
                typeof(double),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_HEADER_HEIGHT)
            );

        public string? StatusMessage
        {
            get { return (string)GetValue(StatusMessageProperty); }
            set { SetValue(StatusMessageProperty, value); }
        }

        public static readonly DependencyProperty StatusMessageProperty =
            DependencyProperty.Register(
                nameof(StatusMessage),
                typeof(string),
                typeof(Grid),
                new FrameworkPropertyMetadata(string.Empty)
            );

        public bool EnableCrosshair
        {
            get { return (bool)GetValue(EnableCrosshairProperty); }
            set { SetValue(EnableCrosshairProperty, value); }
        }

        public static readonly DependencyProperty EnableCrosshairProperty =
            DependencyProperty.Register(
                nameof(EnableCrosshair),
                typeof(bool),
                typeof(Grid),
                new FrameworkPropertyMetadata(false)
            );

        // TODO: add dependency properties for font sizes
        public float CellFontSize
        {
            get { return (float)GetValue(CellFontSizeProperty); }
            set { SetValue(CellFontSizeProperty, value); }
        }

        public static readonly DependencyProperty CellFontSizeProperty =
            DependencyProperty.Register(
                nameof(CellFontSize),
                typeof(float),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_FONT_SIZE)
            );

        public float HeaderFontSize
        {
            get { return (float)GetValue(HeaderFontSizeProperty); }
            set { SetValue(HeaderFontSizeProperty, value); }
        }

        public static readonly DependencyProperty HeaderFontSizeProperty =
            DependencyProperty.Register(
                nameof(HeaderFontSize),
                typeof(float),
                typeof(Grid),
                new FrameworkPropertyMetadata(HierarchyGridViewModel.DEFAULT_FONT_SIZE)
            );

        public string CellFontFamily
        {
            get { return (string)GetValue(CellFontFamilyProperty); }
            set { SetValue(CellFontFamilyProperty, value); }
        }

        public static readonly DependencyProperty CellFontFamilyProperty =
            DependencyProperty.Register(
                nameof(CellFontFamily),
                typeof(string),
                typeof(Grid)
            );

        public string HeaderFontFamily
        {
            get { return (string)GetValue(HeaderFontFamilyProperty); }
            set { SetValue(HeaderFontFamilyProperty, value); }
        }

        public static readonly DependencyProperty HeaderFontFamilyProperty =
            DependencyProperty.Register(
                nameof(HeaderFontFamily),
                typeof(string),
                typeof(Grid)
            );
    }
}