$jobs = @(
    (Start-Job -Name counteractorservice -ScriptBlock {
        kubectl logs -l app=counteractorservice -c counteractorservice --tail 100 --max-log-requests 10 --prefix -f
    })

    (Start-Job -Name greetingactorservice -ScriptBlock {
        kubectl logs -l app=greetingactorservice -c greetingactorservice --tail 100 --max-log-requests 10 --prefix -f
    })
)

try {
    Receive-Job -Job $jobs -Wait
}
finally {
    $jobs | Stop-Job -ErrorAction SilentlyContinue
    $jobs | Remove-Job -Force -ErrorAction SilentlyContinue
}