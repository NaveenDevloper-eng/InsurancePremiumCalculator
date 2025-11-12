export async function calculatePremium(payload) {
  try {
    const resp = await fetch('http://localhost:5000/api/premium/calculate', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    if (!resp.ok) {
      const text = await resp.text();
      throw new Error(text || `API error: ${resp.status}`);
    }

    return resp.json();
  } catch (error) {
    console.error('API Error:', error);
    // Provide more helpful error messages
    if (error instanceof TypeError && error.message === 'Failed to fetch') {
      throw new Error('Cannot connect to backend API at http://localhost:5000. Make sure the backend server is running.');
    }
    throw error;
  }
}
