namespace HtmlToPdf;

public class Constants
{
    public const string ComplexHtml =
        """
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>Invoice</title>
            <style>
                * {
                    margin: 0;
                    padding: 0;
                    box-sizing: border-box;
                }
                
                body {
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    padding: 40px;
                    background: #f5f5f5;
                }
                
                .invoice-container {
                    max-width: 800px;
                    margin: 0 auto;
                    background: white;
                    padding: 40px;
                    box-shadow: 0 2px 10px rgba(0,0,0,0.1);
                }
                
                .header {
                    display: flex;
                    justify-content: space-between;
                    align-items: start;
                    margin-bottom: 40px;
                    padding-bottom: 20px;
                    border-bottom: 3px solid #2c3e50;
                }
                
                .company-info h1 {
                    color: #2c3e50;
                    font-size: 32px;
                    margin-bottom: 10px;
                }
                
                .company-info p {
                    color: #7f8c8d;
                    line-height: 1.6;
                }
                
                .invoice-details {
                    text-align: right;
                }
                
                .invoice-details h2 {
                    color: #e74c3c;
                    font-size: 24px;
                    margin-bottom: 10px;
                }
                
                .invoice-details p {
                    color: #34495e;
                    margin: 5px 0;
                }
                
                .invoice-details .invoice-number {
                    font-weight: bold;
                    font-size: 18px;
                }
                
                .parties {
                    display: flex;
                    justify-content: space-between;
                    margin-bottom: 40px;
                }
                
                .party-section {
                    flex: 1;
                }
                
                .party-section h3 {
                    color: #2c3e50;
                    margin-bottom: 15px;
                    font-size: 16px;
                    text-transform: uppercase;
                    letter-spacing: 1px;
                }
                
                .party-section p {
                    color: #555;
                    line-height: 1.8;
                }
                
                .party-section .name {
                    font-weight: bold;
                    color: #2c3e50;
                    font-size: 18px;
                }
                
                table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-bottom: 30px;
                }
                
                thead {
                    background: #34495e;
                    color: white;
                }
                
                th {
                    padding: 15px;
                    text-align: left;
                    font-weight: 600;
                    text-transform: uppercase;
                    font-size: 12px;
                    letter-spacing: 0.5px;
                }
                
                th.text-right, td.text-right {
                    text-align: right;
                }
                
                tbody tr {
                    border-bottom: 1px solid #ecf0f1;
                }
                
                tbody tr:hover {
                    background: #f8f9fa;
                }
                
                td {
                    padding: 15px;
                    color: #555;
                }
                
                .item-description {
                    color: #7f8c8d;
                    font-size: 14px;
                    margin-top: 5px;
                }
                
                .totals {
                    margin-left: auto;
                    width: 350px;
                }
                
                .total-row {
                    display: flex;
                    justify-content: space-between;
                    padding: 10px 0;
                    border-bottom: 1px solid #ecf0f1;
                }
                
                .total-row.subtotal {
                    font-size: 16px;
                }
                
                .total-row.tax {
                    color: #7f8c8d;
                }
                
                .total-row.grand-total {
                    font-size: 24px;
                    font-weight: bold;
                    color: #2c3e50;
                    border-top: 3px solid #2c3e50;
                    border-bottom: 3px double #2c3e50;
                    padding: 15px 0;
                    margin-top: 10px;
                }
                
                .notes {
                    margin-top: 40px;
                    padding: 20px;
                    background: #f8f9fa;
                    border-left: 4px solid #3498db;
                }
                
                .notes h3 {
                    color: #2c3e50;
                    margin-bottom: 10px;
                    font-size: 16px;
                }
                
                .notes p {
                    color: #555;
                    line-height: 1.8;
                }
                
                .footer {
                    margin-top: 40px;
                    padding-top: 20px;
                    border-top: 1px solid #ecf0f1;
                    text-align: center;
                    color: #7f8c8d;
                    font-size: 14px;
                }
            </style>
        </head>
        <body>
            <div class="invoice-container">
                <div class="header">
                    <div class="company-info">
                        <h1>{{ company.name }}</h1>
                        <p>{{ company.address }}</p>
                        <p>{{ company.city }}, {{ company.state }} {{ company.zip }}</p>
                        <p>{{ company.phone }}</p>
                        <p>{{ company.email }}</p>
                    </div>
                    <div class="invoice-details">
                        <h2>INVOICE</h2>
                        <p class="invoice-number">#{{ invoice.number }}</p>
                        <p><strong>Date:</strong> {{ invoice.date }}</p>
                        <p><strong>Due Date:</strong> {{ invoice.due_date }}</p>
                    </div>
                </div>
                
                <div class="parties">
                    <div class="party-section">
                        <h3>Bill To</h3>
                        <p class="name">{{ customer.name }}</p>
                        <p>{{ customer.address }}</p>
                        <p>{{ customer.city }}, {{ customer.state }} {{ customer.zip }}</p>
                        <p>{{ customer.email }}</p>
                    </div>
                </div>
                
                <table>
                    <thead>
                        <tr>
                            <th>Item</th>
                            <th class="text-right">Quantity</th>
                            <th class="text-right">Unit Price</th>
                            <th class="text-right">Amount</th>
                        </tr>
                    </thead>
                    <tbody>
                        {% for item in items %}
                        <tr>
                            <td>
                                <strong>{{ item.name }}</strong>
                                <div class="item-description">{{ item.description }}</div>
                            </td>
                            <td class="text-right">{{ item.quantity }}</td>
                            <td class="text-right">${{ item.unit_price }}</td>
                            <td class="text-right">${{ item.total }}</td>
                        </tr>
                        {% endfor %}
                    </tbody>
                </table>
                
                <div class="totals">
                    <div class="total-row subtotal">
                        <span>Subtotal:</span>
                        <span>${{ totals.subtotal }}</span>
                    </div>
                    <div class="total-row tax">
                        <span>Tax ({{ totals.tax_rate }}%):</span>
                        <span>${{ totals.tax }}</span>
                    </div>
                    <div class="total-row grand-total">
                        <span>Total:</span>
                        <span>${{ totals.total }}</span>
                    </div>
                </div>
                
                <div class="notes">
                    <h3>Payment Terms</h3>
                    <p>{{ payment.terms }}</p>
                    <p><strong>Payment Method:</strong> {{ payment.method }}</p>
                </div>
                
                <div class="footer">
                    <p>Thank you for your business!</p>
                </div>
            </div>
        </body>
        </html>
        """;

    public const string JsonModel =
        """
        {
          "company": {
            "name": "TechSolutions Inc.",
            "address": "1234 Innovation Drive",
            "city": "San Francisco",
            "state": "CA",
            "zip": "94102",
            "phone": "+1 (555) 123-4567",
            "email": "billing@techsolutions.com"
          },
          "invoice": {
            "number": "INV-2024-0042",
            "date": "November 1, 2024",
            "due_date": "December 1, 2024"
          },
          "customer": {
            "name": "Acme Corporation",
            "address": "5678 Business Blvd",
            "city": "New York",
            "state": "NY",
            "zip": "10001",
            "email": "accounts@acmecorp.com"
          },
          "items": [
            {
              "name": "Website Development",
              "description": "Custom responsive website with CMS integration",
              "quantity": 1,
              "unit_price": "5,000.00",
              "total": "5,000.00"
            },
            {
              "name": "SEO Optimization",
              "description": "3-month SEO campaign with keyword research",
              "quantity": 3,
              "unit_price": "800.00",
              "total": "2,400.00"
            },
            {
              "name": "Cloud Hosting",
              "description": "Annual premium hosting package",
              "quantity": 12,
              "unit_price": "99.00",
              "total": "1,188.00"
            },
            {
              "name": "Technical Support",
              "description": "Priority support package (6 months)",
              "quantity": 6,
              "unit_price": "150.00",
              "total": "900.00"
            }
          ],
          "totals": {
            "subtotal": "9,488.00",
            "tax_rate": "8.5",
            "tax": "806.48",
            "total": "10,294.48"
          },
          "payment": {
            "terms": "Payment is due within 30 days. Late payments are subject to a 1.5% monthly service charge.",
            "method": "Bank Transfer or Credit Card"
          }
        }
        """;
}