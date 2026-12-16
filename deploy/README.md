# deploy/

Empty on purpose. This is where you will write the Kubernetes manifests yourself, starting in Phase 2 of the roadmap.

Suggested order (each step is a PR):

1. `kubectl create deployment` and `kubectl expose` imperatively on a kind cluster, then save the YAML with `--dry-run=client -o yaml` into `deploy/k8s/`.
2. Namespace, Deployments and Services for `api` and `web`; PostgreSQL as a StatefulSet with a PVC.
3. ConfigMap and Secret for the connection string (the API reads `ConnectionStrings__Postgres`).
4. Liveness and readiness probes on `/health/live` and `/health/ready`, plus requests and limits.
5. Migrations as a Job (set `Database__MigrateOnStartup=false` on the Deployment).
6. Ingress routing `/` to `web` and `/api` to `api`.

Later: a Helm chart in `deploy/helm/one-degree` and Argo CD applications in `deploy/argocd/`.
