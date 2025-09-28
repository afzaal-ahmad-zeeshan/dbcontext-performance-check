# DbContext load

Testing the DbContext under various conditions.

Run the test using the following command:

```shell
k6 run --vus 10 --duration 30s script.js
```

To configure the output, use the following flags:

```shell
--out json=summary.json
```
