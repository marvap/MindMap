using MindMap._1_Presentation;
using MindMap._1_Presentation.Components;
using MindMap.Data;
using MindMap.Logical;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MM = MindMap.Presentation.Components;

namespace WpfLineDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public StringBuilder _textBuffer = new StringBuilder();

        public Canvas Canvas
        {
            get
            {
                return MyCanvas;
            }
        }


        public MainWindow()
        {
            InitializeComponent();

            new MindMap._2_Logical.Controller().GlobalInit(this);

            this.Closing += MainWindow_Closing;

            ctor2();
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            Context.Controller.MainWindowIsClosing();
        }

        private void MyCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Ctrl+double-click creates a node. A plain double-click on the canvas does nothing,
            // so its second press must still start a rubber-band selection (click + quick drag
            // is otherwise swallowed as a double-click).
            if (e.ClickCount == 2 && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)))
            {
                Context.Controller.CanvasDoubleClicked(e.GetPosition(MyCanvas));
            }
            else
            {
                mouseleftbutton2(sender, e);
            }
        }

        private void ArrowButton_Click(object sender, RoutedEventArgs e)
        {
            Context.Controller.NavigateUp();
        }

        /// <summary>Set the breadcrumb text from level segments (root first).</summary>
        public void SetBreadcrumb(IReadOnlyList<string> segments)
        {
            // An empty first segment must not leave the leading separator indented.
            BreadcrumbText.Text = string.Join("  ▸  ", segments).TrimStart();
        }

        /// <summary>Enable/disable the ⬅ back button (disabled at the root level).</summary>
        public void SetBackEnabled(bool enabled)
        {
            ArrowButton.IsEnabled = enabled;
        }

        private void ShowTree()
        {
            var tree = new TreeWindow { Owner = this };
            tree.ShowDialog();
        }

        /// <summary>Open the modal date overview (Ctrl+F2, and auto-opened after loading a dated file).</summary>
        public void ShowDateOverview()
        {
            var overview = new DateOverviewWindow { Owner = this };
            overview.ShowDialog();
        }

        private Point _newTextMousePosition;

        private void Window_TextInput(object sender, TextCompositionEventArgs e)
        {
            if (Mouse.GetPosition(MyCanvas) != _newTextMousePosition)
            { 
                _textBuffer.Clear(); // polohová diskontinuita
            }

            if (!Context.Controller.IsEditingActive &&
                !Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl) &&
                !Keyboard.IsKeyDown(Key.LeftAlt) && !Keyboard.IsKeyDown(Key.RightAlt))
            {
                _textBuffer.Append(e.Text);
                _newTextMousePosition = Mouse.GetPosition(MyCanvas);

                if (_textBuffer.Length >= 4 /*&& !e.*/)
                {
                    string text = _textBuffer.ToString();
                    _textBuffer.Clear();

                    //HitTestResult result = VisualTreeHelper.HitTest(MyCanvas, _newTextMousePosition);

                    //if (result != null)
                    //{
                    //    DependencyObject obj = result.VisualHit;

                    //    // projdi strom nahoru, dokud nenajdeš Border
                    //    while (obj != null && !(obj is MM.TextElement))
                    //    {
                    //        obj = VisualTreeHelper.GetParent(obj);
                    //    }

                    //    if (obj is MM.TextElement border)
                    //    {
                    //        // myš je nad Borderem
                    //        MessageBox.Show("Nad Borderem: " + border.Name);
                    //    }
                    //    else
                    //    {
                    //        // myš je jen nad Canvasem (ne nad Borderem)
                    //    }
                    //}

                    Context.Controller.NewTextBeingTyped(_newTextMousePosition, text);
                }
            }
            else
            {
                _textBuffer.Clear();
            }
        }


        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            //System.Diagnostics.Trace.WriteLine("Window: " + e.Key + "   " + _textBuffer.ToString());

            if (e.IsRepeat)
            {
                _textBuffer.Clear(); // repeat nemůže generovat text
            }

            if (e.Key == Key.F1)
            {
                ShowHelp();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.F2)
            {
                bool ctrl = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
                if (ctrl)
                {
                    ShowDateOverview(); // Ctrl+F2 = date overview
                }
                else
                {
                    ShowTree(); // plain F2 = hierarchy tree
                }
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Delete && !Context.Controller.IsEditingActive) // during editing Delete belongs to the editor
            {
                Context.Controller.DeleteRequested();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.F3)
            {
                Context.Controller.FindNext(); // next search match (or the Ctrl+F dialog if none active)
                e.Handled = true;
                return;
            }

            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                bool shift = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);

                // Ctrl+Shift+B/G/R/Y = node background color (must precede Ctrl+B bold)
                if (shift && e.Key == Key.B)
                {
                    Context.Controller.SetColor(NodeColorEnum.Blue);
                }
                else if (shift && e.Key == Key.G)
                {
                    Context.Controller.SetColor(NodeColorEnum.Green);
                }
                else if (shift && e.Key == Key.R)
                {
                    Context.Controller.SetColor(NodeColorEnum.Red);
                }
                else if (shift && e.Key == Key.Y)
                {
                    Context.Controller.SetColor(NodeColorEnum.Yellow);
                }
                else if (e.Key == Key.A)
                {
                    Context.Controller.SaveAs();
                }
                else if (e.Key == Key.S)
                { 
                    Context.Controller.Save();
                }
                else if (e.Key == Key.O)
                {
                    Context.Controller.Open();
                }
                else if (e.Key == Key.N)
                {
                    Context.Controller.New();
                }
                else if (e.Key == Key.C)
                {
                    Context.Controller.Copy();
                }
                else if (e.Key == Key.V && !Context.Controller.IsEditingActive)
                {
                    Context.Controller.Paste();
                }
                else if (e.Key == Key.T)
                {
                    Context.Controller.ConvertLastCopyToPlainText(); // only within 3 s after Ctrl+C
                }
                else if (e.Key == Key.OemPlus || e.Key == Key.Add)
                {
                    Context.Controller.ChangeFontSize(+1);
                }
                else if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
                {
                    Context.Controller.ChangeFontSize(-1);
                }
                else if (e.Key == Key.D0 || e.Key == Key.NumPad0)
                {
                    Context.Controller.ResetFontSize();
                }
                else if (e.Key == Key.B)
                {
                    Context.Controller.ToggleBold();
                }
                else if (e.Key == Key.I)
                {
                    Context.Controller.ToggleItalic();
                }
                else if (e.Key == Key.D)
                {
                    Context.Controller.SetDateForNodeUnderMouse();
                }
                else if (e.Key == Key.F)
                {
                    Context.Controller.OpenSearchDialog();
                }
            }
            if (e.Key == Key.Escape && !Context.Controller.IsEditingActive)
            {
                Context.Controller.ClearSelections();
            }
        }

        /// <summary>Show a short message for 2 s, then fade it out.</summary>
        public void ShowToast(string message)
        {
            ToastText.Text = message;
            Toast.Visibility = Visibility.Visible;

            var animation = new System.Windows.Media.Animation.DoubleAnimationUsingKeyFrames();
            animation.KeyFrames.Add(new System.Windows.Media.Animation.DiscreteDoubleKeyFrame(1, TimeSpan.Zero));
            animation.KeyFrames.Add(new System.Windows.Media.Animation.DiscreteDoubleKeyFrame(1, TimeSpan.FromSeconds(2)));
            animation.KeyFrames.Add(new System.Windows.Media.Animation.LinearDoubleKeyFrame(0, TimeSpan.FromSeconds(2.6)));
            animation.Completed += (_, _) =>
            {
                if (Toast.Opacity == 0) // not restarted by a newer toast meanwhile
                {
                    Toast.Visibility = Visibility.Collapsed;
                }
            };

            Toast.BeginAnimation(OpacityProperty, animation); // replaces any running fade
        }

        private void ShowHelp()
        {
            var help = new HelpWindow { Owner = this };
            help.ShowDialog();
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            //if (KeysPressed.Contains(e.Key))
            //{
            //    KeysPressed.Remove(e.Key);
            //}
        }






        private Point _dragStart;
        private bool _isSelecting;

        private AdornerLayer? _adornerLayer;
        private SelectionAdorner? _selectionAdorner;

        private void ctor2()
        {
            Loaded += (_, _) =>
            {
                _adornerLayer = AdornerLayer.GetAdornerLayer(MyCanvas);
                Context.Controller.OpenWorkFileIfExists();
            };

            //MyCanvas.MouseLeftButtonDown += MyCanvas_MouseLeftButtonDown;
            MyCanvas.MouseMove += MyCanvas_MouseMove;
            MyCanvas.MouseLeftButtonUp += MyCanvas_MouseLeftButtonUp;
        }

        private void mouseleftbutton2(object sender, MouseButtonEventArgs e)
        {
            _dragStart = e.GetPosition(MyCanvas);
            _isSelecting = true;

            if (_adornerLayer != null && _selectionAdorner == null)
            {
                _selectionAdorner = new SelectionAdorner(MyCanvas);
                _adornerLayer.Add(_selectionAdorner);
            }

            if (_selectionAdorner != null)
            {
                _selectionAdorner.SelectionRect = new Rect(_dragStart, _dragStart);
                _selectionAdorner.InvalidateVisual();
            }

            MyCanvas.CaptureMouse();
        }

        private void MyCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isSelecting || _selectionAdorner == null)
                return;

            Point current = e.GetPosition(MyCanvas);

            Rect rect = new Rect(
                new Point(Math.Min(_dragStart.X, current.X), Math.Min(_dragStart.Y, current.Y)),
                new Point(Math.Max(_dragStart.X, current.X), Math.Max(_dragStart.Y, current.Y)));

            _selectionAdorner.SelectionRect = rect;
            _selectionAdorner.InvalidateVisual();
        }

        private void MyCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isSelecting)
                return;

            _isSelecting = false;
            MyCanvas.ReleaseMouseCapture();

            Rect selectionRect = _selectionAdorner?.SelectionRect ?? Rect.Empty;

            if (_selectionAdorner != null && _adornerLayer != null)
            {
                _adornerLayer.Remove(_selectionAdorner);
                _selectionAdorner = null;
            }

            if (selectionRect.Width == 0 && selectionRect.Height == 0)
            {
                Context.Controller.ClearSelections();
                Context.Controller.StopEditingCond();
            }
            else
            { 
                SelectItems(selectionRect);
            }
        }

        private void SelectItems(Rect selectionRect)
        {
            foreach (UIElement child in MyCanvas.Children)
            {
                if (child is MM.TextElement fe)
                {
                    Rect bounds = GetElementBounds(fe);
                    bool isSelected = selectionRect.IntersectsWith(bounds);

                    // sem si dej svoji logiku výběru
                    if (isSelected)
                    {
                        Context.Controller.SetElementAsSelected(fe);
                    }
                }
            }
        }

        private Rect GetElementBounds(FrameworkElement element)
        {
            double left = Canvas.GetLeft(element);
            double top = Canvas.GetTop(element);

            if (double.IsNaN(left)) left = 0;
            if (double.IsNaN(top)) top = 0;

            return new Rect(left, top, element.ActualWidth, element.ActualHeight);
        }

    }
}