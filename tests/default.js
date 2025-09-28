import http from 'k6/http';
import { sleep } from 'k6';
import { expect } from "https://jslib.k6.io/k6-testing/0.5.0/index.js";

export const options = {
  vus: 2,
  duration: '30s',
};

export default function () {
  let res = http.get('https://localhost:7034/api/people');
  expect.soft(res.status).toBe(200);
  sleep(1);
}
