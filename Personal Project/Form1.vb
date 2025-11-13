Public Class CakeSales
    Dim totalAmount As Double

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtDate.Text = Date.Now.ToString("dd/MM/yyyy")
    End Sub

    ' Compute Total
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim vf, cf, rf As Integer
        Dim vs, cs, rs As Integer

        ' Get quantities (use Val to avoid errors if empty)
        vf = Val(txtVanillaFull.Text)
        cf = Val(txtChocolateFull.Text)
        rf = Val(txtRedVelvetFull.Text)
        vs = Val(txtVanillaSlice.Text)
        cs = Val(txtChocolateSlice.Text)
        rs = Val(txtRedVelvetSlice.Text)

        ' Prices
        Dim priceVF As Double = 3000
        Dim priceCF As Double = 3500
        Dim priceRF As Double = 4000
        Dim priceSlice As Double = 250

        ' Calculate totals
        Dim totalFull As Double = (vf * priceVF) + (cf * priceCF) + (rf * priceRF)
        Dim totalSlice As Double = (vs + cs + rs) * priceSlice
        Dim total As Double = totalFull + totalSlice

        txtTotal.Text = "Ksh " & total.ToString("N2")
        totalAmount = total
    End Sub

    ' Generate Receipt
    Private Sub btnReceipt_Click(sender As Object, e As EventArgs) Handles btnReceipt.Click
        rtbReceipt.Clear()
        rtbReceipt.AppendText("        Cake Sales Receipt" & vbCrLf)
        rtbReceipt.AppendText("======================================" & vbCrLf)
        rtbReceipt.AppendText("Customer: " & txtCustomer.Text & vbCrLf)
        rtbReceipt.AppendText("Date: " & txtDate.Text & vbCrLf)
        rtbReceipt.AppendText("--------------------------------------" & vbCrLf)

        Dim vf, cf, rf As Integer
        Dim vs, cs, rs As Integer
        vf = Val(txtVanillaFull.Text)
        cf = Val(txtChocolateFull.Text)
        rf = Val(txtRedVelvetFull.Text)
        vs = Val(txtVanillaSlice.Text)
        cs = Val(txtChocolateSlice.Text)
        rs = Val(txtRedVelvetSlice.Text)

        Dim priceVF As Double = 3000
        Dim priceCF As Double = 3500
        Dim priceRF As Double = 4000
        Dim priceSlice As Double = 250

        If vf > 0 Then rtbReceipt.AppendText("Vanilla Full x" & vf & " ....... Ksh " & vf * priceVF & vbCrLf)
        If cf > 0 Then rtbReceipt.AppendText("Chocolate Full x" & cf & " ..... Ksh " & cf * priceCF & vbCrLf)
        If rf > 0 Then rtbReceipt.AppendText("Red Velvet Full x" & rf & " .... Ksh " & rf * priceRF & vbCrLf)
        If vs > 0 Then rtbReceipt.AppendText("Vanilla Slice x" & vs & " ....... Ksh " & vs * priceSlice & vbCrLf)
        If cs > 0 Then rtbReceipt.AppendText("Chocolate Slice x" & cs & " ..... Ksh " & cs * priceSlice & vbCrLf)
        If rs > 0 Then rtbReceipt.AppendText("Red Velvet Slice x" & rs & " .... Ksh " & rs * priceSlice & vbCrLf)

        rtbReceipt.AppendText("--------------------------------------" & vbCrLf)
        rtbReceipt.AppendText("TOTAL: Ksh " & totalAmount.ToString("N2") & vbCrLf)
        rtbReceipt.AppendText("======================================" & vbCrLf)
        rtbReceipt.AppendText("Thank you for shopping with us!" & vbCrLf)
    End Sub

    ' Clear Button
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtCustomer.Clear()
        txtVanillaFull.Clear()
        txtChocolateFull.Clear()
        txtRedVelvetFull.Clear()
        txtVanillaSlice.Clear()
        txtChocolateSlice.Clear()
        txtRedVelvetSlice.Clear()
        txtTotal.Clear()
        rtbReceipt.Clear()
    End Sub

    ' Exit Button
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

End Class