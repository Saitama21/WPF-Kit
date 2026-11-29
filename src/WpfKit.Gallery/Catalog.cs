namespace WpfKit.Gallery;

internal sealed record Sample(string Section, string Title, string Markup, string? Usage = null)
{
    // All fragments are compiled-in examples. Gallery never parses user-supplied XAML.
    public string Xaml => $$"""
        <StackPanel xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml"
                    xmlns:k="clr-namespace:WpfKit.Core.Controls;assembly=WpfKit.Core">
        {{string.Join("\n", Markup.Split('\n').Select(line => "    " + line))}}
        </StackPanel>
        """;
}

internal static class Catalog
{
    public static readonly Sample[] Samples =
    [
        new("Кнопки", "Кнопки WPF-Kit", """
            <WrapPanel>
                <Button Content="Основная" Style="{DynamicResource Kit.Style.PrimaryButton}" Margin="0,0,8,8" />
                <Button Content="Обычная" Style="{DynamicResource Kit.Style.Button}" Margin="0,0,8,8" />
                <Button Content="Удалить" Style="{DynamicResource Kit.Style.DangerButton}" Margin="0,0,8,8" />
                <Button Content="Недоступна" Style="{DynamicResource Kit.Style.Button}" IsEnabled="False" Margin="0,0,8,8" />
            </WrapPanel>
            """),
        new("Кнопки", "Кнопка Fluent", """
            <ui:Button Appearance="Primary" Content="Сохранить" />
            """),
        new("Ввод", "Поле ввода и флажок", """
            <TextBox Text="Редактируемый текст" Style="{DynamicResource Kit.Style.Input}" Margin="0,0,0,12" />
            <CheckBox Content="Включить редактирование" IsChecked="True"
                      Foreground="{DynamicResource Kit.Brush.Text}" />
            """),
        new("Ввод", "Переключатель Fluent", """
            <ui:ToggleSwitch OnContent="Уведомления включены" OffContent="Уведомления выключены"
                             IsChecked="True" AutomationProperties.Name="Уведомления" />
            """),
        new("Ввод", "Выпадающий список", """
            <ComboBox Width="180" HorizontalAlignment="Left" SelectedIndex="0"
                      AutomationProperties.Name="Единицы измерения">
                <ComboBoxItem Content="Миллиметры" />
                <ComboBoxItem Content="Дюймы" />
            </ComboBox>
            """),
        new("Индикаторы", "Кольцо и линейный сегментный индикатор", """
            <Grid Width="124" Height="124" HorizontalAlignment="Left" Margin="0,0,0,14">
                <k:SegmentMeter Value="{Binding ElementName=Level, Path=Value}"
                                ActiveBrush="{DynamicResource Kit.Brush.Accent}"
                                TrackBrush="{DynamicResource Kit.Brush.Track}" />
                <TextBlock Style="{DynamicResource Kit.Style.Led}" FontSize="24"
                           HorizontalAlignment="Center" VerticalAlignment="Center"
                           Text="{Binding ElementName=Level, Path=Value, StringFormat={}{0:0}%}" />
            </Grid>
            <k:SegmentMeter Ring="False" Segments="20" Height="14" Margin="0,0,0,12"
                            Value="{Binding ElementName=Level, Path=Value}"
                            ActiveBrush="{DynamicResource Kit.Brush.Accent}"
                            TrackBrush="{DynamicResource Kit.Brush.Track}" />
            <Slider x:Name="Level" Minimum="0" Maximum="100" Value="64" TickFrequency="1" MinHeight="28"
                    IsSnapToTickEnabled="True" AutomationProperties.Name="Уровень" />
            """),
        new("Иконки", "Символы Fluent", """
            <WrapPanel>
                <ui:SymbolIcon Symbol="Search24" FontSize="24" Margin="0,0,20,0" ToolTip="Поиск" />
                <ui:SymbolIcon Symbol="Settings24" FontSize="24" Margin="0,0,20,0" ToolTip="Настройки" />
                <ui:SymbolIcon Symbol="Save24" FontSize="24" ToolTip="Сохранить" />
            </WrapPanel>
            """),
        new("Графики", "Сигнал и маркер выборки", """
            <Viewbox Height="148" StretchDirection="DownOnly" HorizontalAlignment="Left">
                <Canvas Width="360" Height="148" Background="{DynamicResource Kit.Brush.Input}">
                    <Path Data="M 16,16 L 16,126 L 344,126 M 16,72 L 344,72"
                          Stroke="{DynamicResource Kit.Brush.Border}" />
                    <Polyline Points="16,99 50,82 95,103 144,54 189,67 235,32 284,52 344,24"
                              Stroke="{DynamicResource Kit.Brush.Accent}" StrokeThickness="3" />
                    <Rectangle Width="2" Height="110" Canvas.Top="16"
                               Canvas.Left="{Binding ElementName=Cursor, Path=Value}"
                               Fill="{DynamicResource Kit.Brush.Muted}" />
                </Canvas>
            </Viewbox>
            <Slider x:Name="Cursor" Minimum="16" Maximum="344" Value="144" MinHeight="28" Margin="0,10,0,0"
                    AutomationProperties.Name="Положение маркера" />
            """),
        new("Анимации", "Подсветка при наведении", """
            <Border Width="180" Height="54" HorizontalAlignment="Left" CornerRadius="10"
                    Background="{DynamicResource Kit.Brush.Hover}">
                <Border.Triggers>
                    <EventTrigger RoutedEvent="MouseEnter">
                        <BeginStoryboard>
                            <Storyboard>
                                <DoubleAnimation Storyboard.TargetProperty="Opacity" To="0.55" Duration="0:0:0.18" />
                            </Storyboard>
                        </BeginStoryboard>
                    </EventTrigger>
                    <EventTrigger RoutedEvent="MouseLeave">
                        <BeginStoryboard>
                            <Storyboard>
                                <DoubleAnimation Storyboard.TargetProperty="Opacity" To="1" Duration="0:0:0.18" />
                            </Storyboard>
                        </BeginStoryboard>
                    </EventTrigger>
                </Border.Triggers>
                <TextBlock Text="Наведи курсор" HorizontalAlignment="Center" VerticalAlignment="Center" />
            </Border>
            """),
        new("Диалоги", "Диалог подтверждения WPF UI", """
            <ui:ContentDialog Title="Подтверждение" PrimaryButtonText="Продолжить" CloseButtonText="Закрыть">
                <TextBlock Text="Продолжить работу с текущими настройками?" TextWrapping="Wrap" />
            </ui:ContentDialog>
            """, "Назначь ContentPresenter свойству DialogHost и вызови await dialog.ShowAsync()."),
        new("Темы", "Палитра активной темы", """
            <Border Style="{DynamicResource Kit.Style.Card}">
                <StackPanel>
                    <TextBlock Text="Поверхность и акцент" FontSize="18" FontWeight="SemiBold" />
                    <TextBlock Text="Выбери тему в боковом меню." Margin="0,4,0,12"
                               Foreground="{DynamicResource Kit.Brush.Muted}" />
                    <Button Content="Действие" Style="{DynamicResource Kit.Style.PrimaryButton}"
                            HorizontalAlignment="Left" />
                </StackPanel>
            </Border>
            """)
    ];
}
