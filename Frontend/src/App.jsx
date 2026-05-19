import React, { useEffect, useMemo, useState } from 'react'
import axios from 'axios'
import './styles.css'

const api = axios.create({
  baseURL: 'http://localhost:5000',
  headers: { 'Content-Type': 'application/json' },
})

function daysUntil(expiryDate) {
  const ms = new Date(expiryDate).getTime() - Date.now()
  return Math.floor(ms / (1000 * 60 * 60 * 24))
}

function medicineRowClass(m) {
  const expiryDays = daysUntil(m.expiryDate)
  if (expiryDays < 30) return 'row-red'
  if (m.quantity < 10) return 'row-yellow'
  return ''
}

export default function App() {
  const [medicines, setMedicines] = useState([])
  const [sales, setSales] = useState([])
  const [search, setSearch] = useState('')

  const filteredMedicines = useMemo(() => {
    const q = search.trim().toLowerCase()
    if (!q) return medicines
    return medicines.filter((m) => (m.fullName || '').toLowerCase().includes(q))
  }, [medicines, search])

  useEffect(() => {
    ;(async () => {
      const [mRes, sRes] = await Promise.all([api.get('/api/medicines'), api.get('/api/sales')])
      setMedicines(mRes.data)
      setSales(sRes.data)
    })()
  }, [])

  async function addMedicine(e) {
    e.preventDefault()
    const form = e.target
    const fd = new FormData(form)

    const payload = {
      fullName: String(fd.get('fullName') || ''),
      brand: String(fd.get('brand') || ''),
      notes: String(fd.get('notes') || ''),
      expiryDate: new Date(String(fd.get('expiryDate'))).toISOString(),
      quantity: Number(fd.get('quantity') || 0),
      price: Number(fd.get('price') || 0),
    }

    await api.post('/api/medicines', payload)
    form.reset()

    const res = await api.get('/api/medicines')
    setMedicines(res.data)
  }

  async function sellMedicine(medicineId, qty) {
    const quantitySold = Number(qty)
    if (!Number.isFinite(quantitySold) || quantitySold <= 0) return

    await api.post('/api/sales', {
      medicineId,
      quantitySold,
    })

    const [mRes, sRes] = await Promise.all([api.get('/api/medicines'), api.get('/api/sales')])
    setMedicines(mRes.data)
    setSales(sRes.data)
  }

  return (
    <div className="page">
      <h1>Pharmacy Inventory</h1>

      <section className="card">
        <h2>Medicines</h2>

        <div className="toolbar">
          <input
            className="input"
            value={search}
            placeholder="Search by medicine name..."
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>

        <form className="grid-form" onSubmit={addMedicine}>
          <input name="fullName" className="input" placeholder="Full name" required />
          <input name="brand" className="input" placeholder="Brand" />
          <input name="notes" className="input" placeholder="Notes" />
          <input name="expiryDate" className="input" type="date" required />
          <input name="quantity" className="input" type="number" min="0" defaultValue={0} />
          <input name="price" className="input" type="number" min="0" step="0.01" defaultValue={0} />
          <button className="btn" type="submit">Add</button>
        </form>

        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Brand</th>
                <th>Expiry</th>
                <th>Quantity</th>
                <th>Price</th>
                <th>Sell</th>
              </tr>
            </thead>
            <tbody>
              {filteredMedicines.map((m) => (
                <tr key={m.id} className={medicineRowClass(m)}>
                  <td>{m.fullName}</td>
                  <td>{m.brand}</td>
                  <td>{new Date(m.expiryDate).toISOString().slice(0, 10)}</td>
                  <td>{m.quantity}</td>
                  <td>{Number(m.price).toFixed(2)}</td>
                  <td>
                    <SellInline medicineId={m.id} maxQuantity={m.quantity} onSell={sellMedicine} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <section className="card">
        <h2>Sales history</h2>
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Medicine</th>
                <th>Sold qty</th>
                <th>Sold at</th>
              </tr>
            </thead>
            <tbody>
              {sales.map((s) => (
                <tr key={s.id}>
                  <td>
                    {(() => {
                      const m = medicines.find((x) => x.id === s.medicineId)
                      return m ? m.fullName : s.medicineId
                    })()}
                  </td>
                  <td>{s.quantitySold}</td>
                  <td>{new Date(s.soldAt).toISOString().slice(0, 19).replace('T', ' ')}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  )
}

function SellInline({ medicineId, maxQuantity, onSell }) {
  const [qty, setQty] = useState(1)

  return (
    <div className="sell-inline">
      <input
        className="input input-sm"
        type="number"
        min="1"
        max={maxQuantity}
        value={qty}
        onChange={(e) => setQty(e.target.value)}
      />
      <button
        className="btn btn-small"
        type="button"
        onClick={() => onSell(medicineId, qty)}
      >
        Sell
      </button>
    </div>
  )
}

