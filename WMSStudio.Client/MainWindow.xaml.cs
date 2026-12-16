using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace WMSStudio.Client;
public partial class MainWindow : Window
{
    private bool outbound, allowClose;
    private int cameraCount;
    private bool weighingMode;
    private readonly ObservableCollection<Record> records = new();
    public MainWindow()
    {
        InitializeComponent();
        Records.ItemsSource = records;
        foreach (var key in new[]{"7","8","9","4","5","6","1","2","3",".","0","清除"})
        {
            var b = new Button { Content = key, MinHeight = 42, Margin = new Thickness(3) };
            b.Click += (_,_) => { if(key=="清除") WeightBox.Text="0"; else if(key!="." || !WeightBox.Text.Contains('.')) WeightBox.Text = WeightBox.Text=="0" && key!="." ? key : WeightBox.Text+key; };
            Keypad.Children.Add(b);
        }
    }
    private void Mode_Click(object sender,RoutedEventArgs e)
    {
        outbound=!outbound;
        TitleText.Text=outbound?"出库作业":"入库作业";
        ModeButton.Content=outbound?"切换入库":"切换出库";
        SubmitButton.Content=outbound?"确认出库":"确认入库";
        SubmitButton.Background=new SolidColorBrush(outbound?Colors.DarkOrange:Colors.ForestGreen);
    }
    private void Submit_Click(object sender,RoutedEventArgs e)
    {
        if(!decimal.TryParse(WeightBox.Text,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var weight)||weight<=0 || Products.SelectedItem is not ComboBoxItem product){MessageBox.Show(this,"请选择品名并输入有效重量。");return;}
        records.Insert(0,new Record(product.Content.ToString()!,weight,DateTime.Now.ToString("HH:mm:ss"),outbound?"出库":"入库"));
        WeightBox.Text="0";
    }
    private void Detail_Click(object sender,RoutedEventArgs e)=>TypeColumn.Visibility=TypeColumn.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;
    private void Query_Click(object sender,RoutedEventArgs e)
    {
        var grid=new DataGrid{ItemsSource=records,IsReadOnly=true,AutoGenerateColumns=true,FontSize=20,RowHeight=48,CanUserAddRows=false};
        new Window{Owner=this,Title="演示记录查询",Content=grid,Width=800,Height=500,WindowStartupLocation=WindowStartupLocation.CenterOwner}.ShowDialog();
    }
    private void Settings_Click(object sender,RoutedEventArgs e)
    {
        var panel=new StackPanel{Margin=new Thickness(20)};
        var combo=new ComboBox{FontSize=24,ItemsSource=new[]{0,1,2,3,4},SelectedItem=cameraCount};
        panel.Children.Add(new TextBlock{Text="摄像头数量（布局占位演示）",FontSize=22});panel.Children.Add(combo);
        var inputMode=new ComboBox{FontSize=24,ItemsSource=new[]{"手动输入模式","重量模式"},SelectedIndex=weighingMode?1:0};
        panel.Children.Add(new TextBlock{Text="重量输入方式",FontSize=22,Margin=new Thickness(0,12,0,4)});panel.Children.Add(inputMode);
        var ok=new Button{Content="应用"};panel.Children.Add(ok);
        var dialog=new Window{Owner=this,Title="设置",Content=panel,Width=440,Height=340,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        ok.Click+=(_,_)=>{cameraCount=(int)combo.SelectedItem;SetWeighingMode(inputMode.SelectedIndex==1);UpdateCameras();dialog.Close();};dialog.ShowDialog();
    }
    private void SetWeighingMode(bool enabled)
    {
        if(weighingMode!=enabled) WeightBox.Text="0";
        weighingMode=enabled;
        Keypad.Visibility=enabled?Visibility.Collapsed:Visibility.Visible;
        WeightBox.IsReadOnly=enabled;
        WeightBox.Focusable=!enabled;
        SubmitButton.IsEnabled=!enabled; // Until a real scale supplies valid readings.
    }
    private void UpdateCameras()
    {
        Cameras.Children.Clear();CameraRow.Height=new GridLength(cameraCount==0?0:150);
        for(int i=0;i<cameraCount;i++) Cameras.Children.Add(new Border{Background=Brushes.DarkSlateGray,Margin=new Thickness(4),Child=new TextBlock{Text=$"摄像头 {i+1} · 未接入",Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
        StatusText.Text=$"演示模式 · {(weighingMode?"重量模式（未接入电子秤）":"手动输入")} · 摄像头占位 {cameraCount} 路";
    }
    private void Exit_Click(object sender,RoutedEventArgs e)=>Close();
    private void OnClosing(object? sender,CancelEventArgs e)
    {
        if(allowClose)return;
        allowClose=MessageBox.Show(this,"确定关闭作业终端（退出软件，不关闭电脑）？","关机提示",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
        e.Cancel=!allowClose;
    }
    public record Record(string Product,decimal Weight,string Time,string Mode);
}