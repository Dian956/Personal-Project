<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CakeSales
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grpFullCakes = New GroupBox()
        dgvMenu = New DataGridView()
        rtbReceipt = New RichTextBox()
        txtDate = New TextBox()
        btnReceipt = New Button()
        lblDate = New Label()
        lblCustomerName = New Label()
        btnExit = New Button()
        btnClear = New Button()
        btnCompute = New Button()
        ListBox1 = New ListBox()
        txtTotal = New TextBox()
        txtVanillaSlice = New TextBox()
        txtChocolateSlice = New TextBox()
        txtRedVelvetSlice = New TextBox()
        lblRedVelvetSlice = New Label()
        txtChocolateFull = New TextBox()
        lblChocolateSlice = New Label()
        txtRedVelvetFull = New TextBox()
        lblVanillaSlice = New Label()
        lblTitle = New Label()
        txtVanillaFull = New TextBox()
        lblRedVelvetFull = New Label()
        lblChocolateFull = New Label()
        lblVanillaFull = New Label()
        txtCustomer = New TextBox()
        grpFullCakes.SuspendLayout()
        CType(dgvMenu, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpFullCakes
        ' 
        grpFullCakes.Controls.Add(dgvMenu)
        grpFullCakes.Controls.Add(rtbReceipt)
        grpFullCakes.Controls.Add(txtDate)
        grpFullCakes.Controls.Add(txtCustomer)
        grpFullCakes.Controls.Add(btnReceipt)
        grpFullCakes.Controls.Add(lblDate)
        grpFullCakes.Controls.Add(lblCustomerName)
        grpFullCakes.Controls.Add(btnExit)
        grpFullCakes.Controls.Add(btnClear)
        grpFullCakes.Controls.Add(btnCompute)
        grpFullCakes.Controls.Add(ListBox1)
        grpFullCakes.Controls.Add(txtTotal)
        grpFullCakes.Controls.Add(txtVanillaSlice)
        grpFullCakes.Controls.Add(txtChocolateSlice)
        grpFullCakes.Controls.Add(txtRedVelvetSlice)
        grpFullCakes.Controls.Add(lblRedVelvetSlice)
        grpFullCakes.Controls.Add(txtChocolateFull)
        grpFullCakes.Controls.Add(lblChocolateSlice)
        grpFullCakes.Controls.Add(txtRedVelvetFull)
        grpFullCakes.Controls.Add(lblVanillaSlice)
        grpFullCakes.Controls.Add(lblTitle)
        grpFullCakes.Controls.Add(txtVanillaFull)
        grpFullCakes.Controls.Add(lblRedVelvetFull)
        grpFullCakes.Controls.Add(lblChocolateFull)
        grpFullCakes.Controls.Add(lblVanillaFull)
        grpFullCakes.Location = New Point(12, 28)
        grpFullCakes.Name = "grpFullCakes"
        grpFullCakes.Size = New Size(1114, 863)
        grpFullCakes.TabIndex = 0
        grpFullCakes.TabStop = False
        grpFullCakes.Text = "Full Cakes"
        ' 
        ' dgvMenu
        ' 
        dgvMenu.AllowUserToOrderColumns = True
        dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMenu.Location = New Point(710, 48)
        dgvMenu.Name = "dgvMenu"
        dgvMenu.RowHeadersWidth = 62
        dgvMenu.Size = New Size(360, 225)
        dgvMenu.TabIndex = 22
        ' 
        ' rtbReceipt
        ' 
        rtbReceipt.Location = New Point(850, 583)
        rtbReceipt.Name = "rtbReceipt"
        rtbReceipt.Size = New Size(233, 204)
        rtbReceipt.TabIndex = 21
        rtbReceipt.Text = ""
        ' 
        ' txtDate
        ' 
        txtDate.Location = New Point(286, 153)
        txtDate.Name = "txtDate"
        txtDate.Size = New Size(150, 31)
        txtDate.TabIndex = 20
        ' 
        ' btnReceipt
        ' 
        btnReceipt.Location = New Point(227, 563)
        btnReceipt.Name = "btnReceipt"
        btnReceipt.Size = New Size(138, 71)
        btnReceipt.TabIndex = 18
        btnReceipt.Text = "Receipt"
        btnReceipt.UseVisualStyleBackColor = True
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(125, 159)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(53, 25)
        lblDate.TabIndex = 17
        lblDate.Text = "Date:"
        ' 
        ' lblCustomerName
        ' 
        lblCustomerName.AutoSize = True
        lblCustomerName.Location = New Point(125, 87)
        lblCustomerName.Name = "lblCustomerName"
        lblCustomerName.Size = New Size(93, 25)
        lblCustomerName.TabIndex = 16
        lblCustomerName.Text = "Customer:"
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(650, 557)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(149, 77)
        btnExit.TabIndex = 15
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(444, 557)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(149, 77)
        btnClear.TabIndex = 14
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnCompute
        ' 
        btnCompute.Location = New Point(35, 557)
        btnCompute.Name = "btnCompute"
        btnCompute.Size = New Size(132, 77)
        btnCompute.TabIndex = 13
        btnCompute.Text = "Compute"
        btnCompute.UseVisualStyleBackColor = True
        ' 
        ' ListBox1
        ' 
        ListBox1.BackColor = SystemColors.ScrollBar
        ListBox1.Font = New Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 25
        ListBox1.Items.AddRange(New Object() {"Available cakes and Prices", "Vanilla Full Cake ............. Ksh 3000", "Chocolate Full Cake ........... Ksh 3500", "Red Velvet Full Cake .......... Ksh 4000", "Vanilla Slice ................. Ksh 250", "Chocolate Slice ............... Ksh 250", "Red Velvet Slice .............. Ksh 250"})
        ListBox1.Location = New Point(16, 283)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(349, 204)
        ListBox1.TabIndex = 12
        ' 
        ' txtTotal
        ' 
        txtTotal.Location = New Point(933, 525)
        txtTotal.Name = "txtTotal"
        txtTotal.ReadOnly = True
        txtTotal.Size = New Size(150, 31)
        txtTotal.TabIndex = 11
        ' 
        ' txtVanillaSlice
        ' 
        txtVanillaSlice.Location = New Point(933, 305)
        txtVanillaSlice.Name = "txtVanillaSlice"
        txtVanillaSlice.Size = New Size(150, 31)
        txtVanillaSlice.TabIndex = 10
        ' 
        ' txtChocolateSlice
        ' 
        txtChocolateSlice.Location = New Point(933, 381)
        txtChocolateSlice.Name = "txtChocolateSlice"
        txtChocolateSlice.Size = New Size(150, 31)
        txtChocolateSlice.TabIndex = 9
        ' 
        ' txtRedVelvetSlice
        ' 
        txtRedVelvetSlice.Location = New Point(933, 456)
        txtRedVelvetSlice.Name = "txtRedVelvetSlice"
        txtRedVelvetSlice.Size = New Size(150, 31)
        txtRedVelvetSlice.TabIndex = 8
        ' 
        ' lblRedVelvetSlice
        ' 
        lblRedVelvetSlice.AutoSize = True
        lblRedVelvetSlice.Location = New Point(762, 462)
        lblRedVelvetSlice.Name = "lblRedVelvetSlice"
        lblRedVelvetSlice.Size = New Size(138, 25)
        lblRedVelvetSlice.TabIndex = 4
        lblRedVelvetSlice.Text = "Red Velvet Slice:"
        ' 
        ' txtChocolateFull
        ' 
        txtChocolateFull.Location = New Point(546, 362)
        txtChocolateFull.Name = "txtChocolateFull"
        txtChocolateFull.Size = New Size(150, 31)
        txtChocolateFull.TabIndex = 7
        ' 
        ' lblChocolateSlice
        ' 
        lblChocolateSlice.AutoSize = True
        lblChocolateSlice.Location = New Point(762, 384)
        lblChocolateSlice.Name = "lblChocolateSlice"
        lblChocolateSlice.Size = New Size(135, 25)
        lblChocolateSlice.TabIndex = 3
        lblChocolateSlice.Text = "Chocolate Slice:"
        ' 
        ' txtRedVelvetFull
        ' 
        txtRedVelvetFull.Location = New Point(546, 456)
        txtRedVelvetFull.Name = "txtRedVelvetFull"
        txtRedVelvetFull.Size = New Size(150, 31)
        txtRedVelvetFull.TabIndex = 6
        ' 
        ' lblVanillaSlice
        ' 
        lblVanillaSlice.AutoSize = True
        lblVanillaSlice.Location = New Point(762, 311)
        lblVanillaSlice.Name = "lblVanillaSlice"
        lblVanillaSlice.Size = New Size(106, 25)
        lblVanillaSlice.TabIndex = 2
        lblVanillaSlice.Text = "Vanilla Slice:"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Cooper Black", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(402, 27)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(181, 21)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Cake Sales System"
        ' 
        ' txtVanillaFull
        ' 
        txtVanillaFull.Location = New Point(546, 296)
        txtVanillaFull.Name = "txtVanillaFull"
        txtVanillaFull.Size = New Size(150, 31)
        txtVanillaFull.TabIndex = 5
        ' 
        ' lblRedVelvetFull
        ' 
        lblRedVelvetFull.AutoSize = True
        lblRedVelvetFull.Location = New Point(415, 462)
        lblRedVelvetFull.Name = "lblRedVelvetFull"
        lblRedVelvetFull.Size = New Size(98, 25)
        lblRedVelvetFull.TabIndex = 3
        lblRedVelvetFull.Text = "Red Velvet:"
        ' 
        ' lblChocolateFull
        ' 
        lblChocolateFull.AutoSize = True
        lblChocolateFull.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblChocolateFull.Location = New Point(387, 371)
        lblChocolateFull.Name = "lblChocolateFull"
        lblChocolateFull.Size = New Size(137, 22)
        lblChocolateFull.TabIndex = 2
        lblChocolateFull.Text = "Chocolate Full:"
        ' 
        ' lblVanillaFull
        ' 
        lblVanillaFull.AutoSize = True
        lblVanillaFull.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblVanillaFull.Location = New Point(402, 305)
        lblVanillaFull.Name = "lblVanillaFull"
        lblVanillaFull.Size = New Size(117, 22)
        lblVanillaFull.TabIndex = 1
        lblVanillaFull.Text = "Vanilla Full:"
        ' 
        ' txtCustomer
        ' 
        txtCustomer.Location = New Point(286, 81)
        txtCustomer.Name = "txtCustomer"
        txtCustomer.Size = New Size(150, 31)
        txtCustomer.TabIndex = 19
        ' 
        ' CakeSales
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(1199, 926)
        Controls.Add(grpFullCakes)
        Name = "CakeSales"
        Text = "Cake Sales"
        grpFullCakes.ResumeLayout(False)
        grpFullCakes.PerformLayout()
        CType(dgvMenu, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpFullCakes As GroupBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblChocolateFull As Label
    Friend WithEvents lblVanillaFull As Label
    Friend WithEvents lblRedVelvetSlice As Label
    Friend WithEvents txtChocolateFull As TextBox
    Friend WithEvents lblChocolateSlice As Label
    Friend WithEvents txtRedVelvetFull As TextBox
    Friend WithEvents lblVanillaSlice As Label
    Friend WithEvents txtVanillaFull As TextBox
    Friend WithEvents lblRedVelvetFull As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtVanillaSlice As TextBox
    Friend WithEvents txtChocolateSlice As TextBox
    Friend WithEvents txtRedVelvetSlice As TextBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCompute As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblDate As Label
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents btnReceipt As Button
    Friend WithEvents txtDate As TextBox
    Friend WithEvents rtbReceipt As RichTextBox
    Friend WithEvents dgvMenu As DataGridView
    Friend WithEvents txtCustomer As TextBox

End Class
