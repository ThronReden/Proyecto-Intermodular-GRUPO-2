const ES_LOCAL = ["localhost", "127.0.0.1"].includes(window.location.hostname);

const API_URL = ES_LOCAL
  ? "http://localhost:5134"
  : "https://hstdngk6-7077.uks1.devtunnels.ms";