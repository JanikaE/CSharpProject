using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using UsefulTools.Helpers;

namespace UsefulTools.Tabs
{
    /// <summary>
    /// JWT 解码工具页。
    /// </summary>
    public sealed partial class JwtTab : UserControl
    {
        /// <summary>
        /// 初始化解码界面并监听令牌变化。
        /// </summary>
        public JwtTab()
        {
            InitializeComponent();
            InputTextBox.TextChanged += InputTextBox_TextChanged;
        }

        /// <summary>
        /// 输入变化时清除上一次的结果和错误提示。
        /// </summary>
        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            HeaderTextBox.Text = PayloadTextBox.Text = SignatureTextBox.Text = string.Empty;
            ErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// 解码并显示令牌内容。
        /// </summary>
        private void DecodeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                (HeaderTextBox.Text, PayloadTextBox.Text, SignatureTextBox.Text) = JwtHelper.Decode(InputTextBox.Text);
            }
            catch (FormatException ex)
            {
                ErrorTextBlock.Text = ex.Message;
                ErrorTextBlock.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// 清空令牌并将焦点移回输入框。
        /// </summary>
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = string.Empty;
            ErrorTextBlock.Visibility = Visibility.Collapsed;
            InputTextBox.Focus(FocusState.Programmatic);
        }
    }
}
