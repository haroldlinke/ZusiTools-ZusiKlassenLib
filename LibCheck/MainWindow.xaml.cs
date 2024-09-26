using log4net;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using ZusiKlassenLib;
using ZusiKlassenLib.Fahrplan;
using ZusiKlassenLib.Landscape;
using ZusiKlassenLib.Route;
using ZusiKlassenLib.Texture;
using ZusiKlassenLib.TimeTable;
using ZusiKlassenLib.Vehicle;

namespace LibCheck
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // L3SRZF
        // Landscapes   /L.
        // Objects      /3.
        // Routes       /S.
        // Timetables   /F.
        // Trains       /Z.
        // Vehicles     /R

        private static readonly ILog _log = LogManager.GetLogger(typeof(MainWindow));
        private static readonly CancellationTokenSource[] _ctss = new CancellationTokenSource[] { new(), new(), new(), new(), new(), new() };
        private static readonly ManualResetEvent[] _mres = new ManualResetEvent[] { new(true), new(true), new(true), new(true), new(true), new(true) };

        private static readonly DependencyPropertyKey _nLandscapesKey = DependencyProperty.RegisterReadOnly(
            "CountLandscapes",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountLandscapesProperty = _nLandscapesKey.DependencyProperty;
        public int CountLandscapes
        {
            get => (int)GetValue(CountLandscapesProperty);
            private set => SetValue(_nLandscapesKey, value);
        }

        private static readonly DependencyPropertyKey _nObjectsKey = DependencyProperty.RegisterReadOnly(
            "CountObjects",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountObjectsProperty = _nObjectsKey.DependencyProperty;
        public int CountObjects
        {
            get => (int)GetValue(CountObjectsProperty);
            private set => SetValue(_nObjectsKey, value);
        }

        private static readonly DependencyPropertyKey _nRoutesKey = DependencyProperty.RegisterReadOnly(
            "CountRoutes",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountRoutesProperty = _nRoutesKey.DependencyProperty;
        public int CountRoutes
        {
            get => (int)GetValue(CountRoutesProperty);
            private set => SetValue(_nRoutesKey, value);
        }

        private static readonly DependencyPropertyKey _nTimetablesKey = DependencyProperty.RegisterReadOnly(
            "CountTimetables",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountTimetablesProperty = _nTimetablesKey.DependencyProperty;
        public int CountTimetables
        {
            get => (int)GetValue(CountTimetablesProperty);
            private set => SetValue(_nTimetablesKey, value);
        }

        private static readonly DependencyPropertyKey _nTrainsKey = DependencyProperty.RegisterReadOnly(
            "CountTrains",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountTrainsProperty = _nTrainsKey.DependencyProperty;
        public int CountTrains
        {
            get => (int)GetValue(CountTrainsProperty);
            private set => SetValue(_nTrainsKey, value);
        }

        private static readonly DependencyPropertyKey _nVehiclesKey = DependencyProperty.RegisterReadOnly(
            "CountVehicles",
            typeof(int),
            typeof(MainWindow),
            new PropertyMetadata(0));
        public static readonly DependencyProperty CountVehiclesProperty = _nVehiclesKey.DependencyProperty;
        public int CountVehicles
        {
            get => (int)GetValue(CountVehiclesProperty);
            private set => SetValue(_nVehiclesKey, value);
        }

        private static readonly DependencyPropertyKey _runningLandscapesKey = DependencyProperty.RegisterReadOnly(
            "IsRunningLandscapes",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningLandscapesProperty = _runningLandscapesKey.DependencyProperty;
        public bool IsRunningLandscapes
        {
            get => (bool)GetValue(IsRunningLandscapesProperty);
            private set => SetValue(_runningLandscapesKey, value);
        }

        private static readonly DependencyPropertyKey _runningObjectsKey = DependencyProperty.RegisterReadOnly(
            "IsRunningObjects",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningObjectsProperty = _runningObjectsKey.DependencyProperty;
        public bool IsRunningObjects
        {
            get => (bool)GetValue(IsRunningObjectsProperty);
            private set => SetValue(_runningObjectsKey, value);
        }

        private static readonly DependencyPropertyKey _runningRoutesKey = DependencyProperty.RegisterReadOnly(
            "IsRunningRoutes",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningRoutesProperty = _runningRoutesKey.DependencyProperty;
        public bool IsRunningRoutes
        {
            get => (bool)GetValue(IsRunningRoutesProperty);
            private set => SetValue(_runningRoutesKey, value);
        }

        private static readonly DependencyPropertyKey _runningTimetablesKey = DependencyProperty.RegisterReadOnly(
            "IsRunningTimetables",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningTimetablesProperty = _runningTimetablesKey.DependencyProperty;
        public bool IsRunningTimetables
        {
            get => (bool)GetValue(IsRunningTimetablesProperty);
            private set => SetValue(_runningTimetablesKey, value);
        }

        private static readonly DependencyPropertyKey _runningTrainsKey = DependencyProperty.RegisterReadOnly(
            "IsRunningTrains",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningTrainsProperty = _runningTrainsKey.DependencyProperty;
        public bool IsRunningTrains
        {
            get => (bool)GetValue(IsRunningTrainsProperty);
            private set => SetValue(_runningTrainsKey, value);
        }

        private static readonly DependencyPropertyKey _runningVehiclesKey = DependencyProperty.RegisterReadOnly(
            "IsRunningVehicles",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public static readonly DependencyProperty IsRunningVehiclesProperty = _runningVehiclesKey.DependencyProperty;
        public bool IsRunningVehicles
        {
            get => (bool)GetValue(IsRunningVehiclesProperty);
            private set => SetValue(_runningVehiclesKey, value);
        }

        public static readonly DependencyProperty RunLandscapesProperty = DependencyProperty.Register(
            "RunLandscapes",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunLandscapes
        {
            get => (bool)GetValue(RunLandscapesProperty);
            set => SetValue(RunLandscapesProperty, value);
        }

        public static readonly DependencyProperty RunObjectsProperty = DependencyProperty.Register(
            "RunObjects",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunObjects
        {
            get => (bool)GetValue(RunObjectsProperty);
            set => SetValue(RunObjectsProperty, value);
        }

        public static readonly DependencyProperty RunRoutesProperty = DependencyProperty.Register(
            "RunRoutes",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunRoutes
        {
            get => (bool)GetValue(RunRoutesProperty);
            set => SetValue(RunRoutesProperty, value);
        }

        public static readonly DependencyProperty RunTimetablesProperty = DependencyProperty.Register(
            "RunTimetables",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunTimetables
        {
            get => (bool)GetValue(RunTimetablesProperty);
            set => SetValue(RunTimetablesProperty, value);
        }

        public static readonly DependencyProperty RunTrainsProperty = DependencyProperty.Register(
            "RunTrains",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunTrains
        {
            get => (bool)GetValue(RunTrainsProperty);
            set => SetValue(RunTrainsProperty, value);
        }

        public static readonly DependencyProperty RunVehiclesProperty = DependencyProperty.Register(
            "RunVehicles",
            typeof(bool),
            typeof(MainWindow),
            new PropertyMetadata(false));
        public bool RunVehicles
        {
            get => (bool)GetValue(RunVehiclesProperty);
            set => SetValue(RunVehiclesProperty, value);
        }

        public static readonly RoutedUICommand StartCommand = new("Los", "StartCommand", typeof(MainWindow));

        public MainWindow()
        {
            InitializeComponent();

            CommandBindings.Add(new(StartCommand, OnStart, OnCanStart));

            Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            if (IsRunning())
            {
                foreach (CancellationTokenSource cts in _ctss)
                {
                    cts.Cancel();
                }
                foreach (ManualResetEvent mre in _mres)
                {
                    mre.WaitOne();
                }
            }
        }

        private bool IsRunning()
        {
            return IsRunningLandscapes || IsRunningObjects || IsRunningRoutes || IsRunningTimetables || IsRunningTrains || IsRunningVehicles;
        }

        private void OnCanStart(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = !IsRunning() && (RunLandscapes || RunObjects || RunRoutes || RunTimetables || RunTrains || RunVehicles);
        }

        private void OnStart(object sender, ExecutedRoutedEventArgs e)
        {
            CountLandscapes = CountObjects = CountRoutes = CountTimetables = CountTrains = CountVehicles = 0;
            for (int i = 0; i < _mres.Length; i++)
            {
                _mres[i].Set();
            }

            StringBuilder sb = new();
            sb.AppendFormat("test run at {0} [", DateTime.Now.ToString("G"));

            bool comma = false;
            if (RunLandscapes)
            {
                comma = true;
                sb.Append("Landscapes");
            }
            if (RunObjects)
            {
                if (comma)
                {
                    sb.Append(", ");
                }
                comma = true;
                sb.Append("Objects");
            }
            if (RunRoutes)
            {
                if (comma)
                {
                    sb.Append(", ");
                }
                comma = true;
                sb.Append("Routes");
            }
            if (RunTimetables)
            {
                if (comma)
                {
                    sb.Append(", ");
                }
                comma = true;
                sb.Append("Timetables");
            }
            if (RunTrains)
            {
                if (comma)
                {
                    sb.Append(", ");
                }
                comma = true;
                sb.Append("Trains");
            }
            if (RunVehicles)
            {
                if (comma)
                {
                    sb.Append(", ");
                }
                sb.Append("Vehicles");
            }
            sb.Append(']');
            _log.Debug(sb.ToString());

            // Landschaft (Strecken) /L
            if (RunLandscapes)
            {
                IsRunningLandscapes = true;
                CheckLandscapesAsync(_ctss[0].Token);
            }
            // 3D-Objekte /3
            if (RunObjects)
            {
                IsRunningObjects = true;
                Check3DObjectsAsync(_ctss[1].Token);
            }
            // Strecken /S
            if (RunRoutes)
            {
                IsRunningRoutes = true;
                CheckRoutesAsync(_ctss[2].Token);
            }
            // Rollmaterial /R
            if (RunVehicles)
            {
                IsRunningVehicles = true; ;
                CheckVehiclesAsync(_ctss[3].Token);
            }
            // Züge (Fahrpläne) /Z
            if (RunTrains)
            {
                IsRunningTrains = true;
                CheckTrainsAsync(_ctss[4].Token);
            }
            // Fahrpläne /F
            if (RunTimetables)
            {
                IsRunningTimetables = true;
                CheckTimeTablesAsync(_ctss[5].Token);
            }
        }

        private async void Check3DObjectsAsync(CancellationToken cancellationToken)
        {
            _mres[1].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + @"RollingStock";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.ls3", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                LandschaftsDatei d = new(filename);
                                d.Parse();
                                if (d.Root.Objects.Count > 0)
                                {
                                    _ = d.Root.CreateModel();
                                }
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex.ToString());
                            }
                            finally
                            {
                                TextureImageCache.CleanUp();
                            }
                            Dispatcher.Invoke(() => CountObjects++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[1].Set();
            IsRunningObjects = false;
        }

        private async void CheckLandscapesAsync(CancellationToken cancellationToken)
        {
            _mres[0].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + @"Routes";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.ls3", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                LandschaftsDatei d = new(filename);
                                d.Parse(true);
                                if (d.Root?.Objects.Count > 0)
                                {
                                    _ = d.Root.CreateModel();
                                }
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex.ToString());
                            }
                            finally
                            {
                                TextureImageCache.CleanUp();
                            }
                            Dispatcher.Invoke(() => CountLandscapes++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[0].Set();
            IsRunningLandscapes = false;
        }

        private async void CheckRoutesAsync(CancellationToken cancellationToken)
        {
            _mres[2].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + @"Routes";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.st3", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                StreckenDatei d = new(filename);
                                d.Parse();
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex.ToString());
                            }
                            Dispatcher.Invoke(() => CountRoutes++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[2].Set();
            IsRunningRoutes = false;
        }

        private async void CheckTimeTablesAsync(CancellationToken cancellationToken)
        {
            _mres[5].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + "TimeTables";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.fpn", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                TimeTableFile d = new(filename);
                                d.Parse();
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex.ToString());
                            }
                            Dispatcher.Invoke(() => CountTimetables++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[5].Set();
            IsRunningTimetables = false;
        }

        private async void CheckTrainsAsync(CancellationToken cancellationToken)
        {
            _mres[4].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + "TimeTables";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.trn", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                ZugDatei d = new(null, filename);
                                d.Parse();
                                _ = d.Root.Buchfahrplan;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine();
                                Console.WriteLine(ex.Message);
                                _log.Error(ex.ToString());
                            }
                            Dispatcher.Invoke(() => CountTrains++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[4].Set();
            IsRunningTrains = false;
        }

        private async void CheckVehiclesAsync(CancellationToken cancellationToken)
        {
            _mres[3].Reset();

            await Task.Run(() =>
            {
                foreach (string dataPath in Zusi.DataPath)
                {
                    if (cancellationToken.IsCancellationRequested)
                        break;
                    if (string.IsNullOrEmpty(dataPath))
                        continue;

                    string path = dataPath + "RollingStock";
                    if (Directory.Exists(path))
                    {
                        foreach (string filename in Directory.EnumerateFiles(path, "*.fzg", SearchOption.AllDirectories))
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            try
                            {
                                FahrzeugDatei d = new(filename);
                                d.Parse();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine();
                                Console.WriteLine(ex.Message);
                                _log.Error(ex.ToString());
                            }
                            Dispatcher.Invoke(() => CountVehicles++);
                        }
                    }
                }
            }, cancellationToken);

            _mres[3].Reset();
            IsRunningVehicles = false;
        }
    }
}
