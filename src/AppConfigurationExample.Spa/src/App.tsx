import "@mantine/core/styles.css";
import { useState, useEffect } from "react";
import { Button, Card, Container, DataList, Divider, Grid, Group, MantineProvider, Space, Stack, Title } from "@mantine/core";
import { theme } from "./theme";

interface EnvironmentResponse {
    applicationName: string;
    environmentName: string;
}

interface ConnectionStringsResponse {
    appDb: string;
    dataLake: string;
}

interface SettingsResponse {
    aladdin: {
        host: string;
        apiKey: string;
    };
    someSection: {
        someValue: string;
        otherValue: string;
        yetAnotherValue: string;
    };
}

function App() {
    const [environment, setEnvironment] = useState<EnvironmentResponse | null>(null);
    const [connectionStrings, setConnectionStrings] = useState<ConnectionStringsResponse | null>(null);
    const [options, setOptions] = useState<SettingsResponse | null>(null);
    const [optionsSnapshot, setOptionsSnapshot] = useState<SettingsResponse | null>(null);
    const [optionsMonitor, setOptionsMonitor] = useState<SettingsResponse | null>(null);
    const [refreshingConnectionStrings, setRefreshingConnectionStrings] = useState(false);
    const [refreshingOptions, setRefreshingOptions] = useState(false);
    const [refreshingSnapshot, setRefreshingSnapshot] = useState(false);

    useEffect(() => {
        Promise.all([
            fetch("/api/environment").then((r) => r.json()),
            fetch("/api/connection-strings").then((r) => r.json()),
            fetch("/api/options").then((r) => r.json()),
            fetch("/api/options-snapshot").then((r) => r.json()),
        ]).then(([environment, connectionStrings, options, optionsSnapshot]) => {
            setEnvironment(environment);
            setConnectionStrings(connectionStrings);
            setOptions(options);
            setOptionsSnapshot(optionsSnapshot);
        });
    }, []);

    useEffect(() => {
        const eventSource = new EventSource("/api/options-monitor");

        eventSource.addEventListener("settings-changed", (event) => {
            const newOptionsMonitor = JSON.parse(event.data);
            setOptionsMonitor(newOptionsMonitor);
        });

        return () => {
            eventSource.close();
        };
    }, []);

    const refreshConnectionStrings = () => {
        setRefreshingConnectionStrings(true);
        fetch("/api/connection-strings")
            .then((r) => r.json())
            .then((data) => setConnectionStrings(data))
            .finally(() => setRefreshingConnectionStrings(false));
    };

    const refreshOptions = () => {
        setRefreshingOptions(true);
        fetch("/api/options")
            .then((r) => r.json())
            .then((data) => setOptions(data))
            .finally(() => setRefreshingOptions(false));
    };

    const refreshOptionsSnapshot = () => {
        setRefreshingSnapshot(true);
        fetch("/api/options-snapshot")
            .then((r) => r.json())
            .then((data) => setOptionsSnapshot(data))
            .finally(() => setRefreshingSnapshot(false));
    };

    return (
        <MantineProvider theme={theme}>
            <Container size="xxl" py="xl">
                <Stack gap="lg">
                    <Title order={2}>App Configuration Example</Title>

                    <Grid>
                        <Grid.Col span={4}>
                            <Card shadow="sm" padding="lg" radius="md" withBorder>
                                <Title order={3}>Environment</Title>
                                <Divider my="sm" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Application</DataList.ItemLabel>
                                        <DataList.ItemValue>{environment?.applicationName}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Environment</DataList.ItemLabel>
                                        <DataList.ItemValue>{environment?.environmentName}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                            </Card>
                        </Grid.Col>
                        <Grid.Col span={4}>
                            <Card shadow="sm" padding="lg" radius="md" withBorder>
                                <Group justify="space-between">
                                    <Title order={3}>Connection Strings</Title>
                                    <Button size="xs" variant="light" onClick={refreshConnectionStrings} loading={refreshingConnectionStrings}>
                                        Refresh
                                    </Button>
                                </Group>
                                <Divider my="sm" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>App DB</DataList.ItemLabel>
                                        <DataList.ItemValue>{connectionStrings?.appDb}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Data lake</DataList.ItemLabel>
                                        <DataList.ItemValue>{connectionStrings?.dataLake}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                            </Card>
                        </Grid.Col>
                    </Grid>
                    <Grid>
                        <Grid.Col span={4}>
                            <Card shadow="sm" padding="lg" radius="md" withBorder>
                                <Group justify="space-between">
                                    <Title order={3}>IOptionsMonitor</Title>
                                </Group>
                                <Divider my="sm" />
                                <Title order={6}>Aladdin</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Host</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsMonitor?.aladdin.host}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Api key</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsMonitor?.aladdin.apiKey}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                                <Divider my="sm" />
                                <Title order={6}>SomeSection</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Some value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsMonitor?.someSection.someValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Other value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsMonitor?.someSection.otherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Yet another value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsMonitor?.someSection.yetAnotherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                            </Card>
                        </Grid.Col>
                        <Grid.Col span={4}>
                            <Card shadow="sm" padding="lg" radius="md" withBorder>
                                <Group justify="space-between">
                                    <Title order={3}>IOptionsSnapshot</Title>
                                    <Button size="xs" variant="light" onClick={refreshOptionsSnapshot} loading={refreshingSnapshot}>
                                        Refresh
                                    </Button>
                                </Group>
                                <Divider my="sm" />
                                <Title order={6}>Aladdin</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Host</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsSnapshot?.aladdin.host}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Api key</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsSnapshot?.aladdin.apiKey}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                                <Divider my="sm" />
                                <Title order={6}>SomeSection</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Some value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsSnapshot?.someSection.someValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Other value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsSnapshot?.someSection.otherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Yet another value</DataList.ItemLabel>
                                        <DataList.ItemValue>{optionsSnapshot?.someSection.yetAnotherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                            </Card>
                        </Grid.Col>
                        <Grid.Col span={4}>
                            <Card shadow="sm" padding="lg" radius="md" withBorder>
                                <Group justify="space-between">
                                    <Title order={3}>IOptions</Title>
                                    <Button size="xs" variant="light" onClick={refreshOptions} loading={refreshingOptions}>
                                        Refresh
                                    </Button>
                                </Group>
                                <Divider my="sm" />
                                <Title order={6}>Aladdin</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Host</DataList.ItemLabel>
                                        <DataList.ItemValue>{options?.aladdin.host}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Api key</DataList.ItemLabel>
                                        <DataList.ItemValue>{options?.aladdin.apiKey}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                                <Divider my="sm" />
                                <Title order={6}>SomeSection</Title>
                                <Space h="xs" />
                                <DataList>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Some value</DataList.ItemLabel>
                                        <DataList.ItemValue>{options?.someSection.someValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Other value</DataList.ItemLabel>
                                        <DataList.ItemValue>{options?.someSection.otherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                    <DataList.Item>
                                        <DataList.ItemLabel>Yet another value</DataList.ItemLabel>
                                        <DataList.ItemValue>{options?.someSection.yetAnotherValue}</DataList.ItemValue>
                                    </DataList.Item>
                                </DataList>
                            </Card>
                        </Grid.Col>
                    </Grid>
                </Stack>
            </Container>
        </MantineProvider>
    );
}

export default App;
