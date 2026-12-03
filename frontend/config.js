const ES_LOCAL = ["localhost", "127.0.0.1"].includes(window.location.hostname);

const API_URL = ES_LOCAL
  ? "http://localhost:5134"
  : "http://172.26.195.191:5134";