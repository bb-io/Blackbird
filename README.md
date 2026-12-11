# Blackbird.io Blackbird Service API

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

This is the Blackbird Service API app for Blackbird. We can hear you thinking, isn't that a bit too Blackbird-ception? On the contrary! With the Blackbird Service API app you can orchestrate workflows that involve Blackbird itself. Common use cases are Flight logging, error handling and user management.

With the Blackbird app you can connect to _any_ Blackbird instance independent of hosted environment or organization. This means that you are not limited to your own organization.

## Before setting up

Before you can connect you need to make sure that:

- You have permission to manage API keys in the Blackbird organization you want to connect to.

## Obtaining an API key

Follow the [API-key management guide](https://docs.blackbird.io/api/api-keys/) to create an API key:

1. Sign in to Blackbird, select the organization, and open [_Settings → Organization → API Keys_](https://fly.blackbird.io/settings/api).
2. Create a key and give it a name that identifies this app connection.
3. Grant the key access to each Nest the app should be able to access.
4. Select the permissions required by the actions you plan to use. For example, select _Birds → View_ to search or get birds, _Birds → Run_ to fly birds, and _Flights → View_ to read flights and their logs. Nest access and action permissions are separate requirements; configure both.
5. To use the events, select **Webhooks manage** at the bottom of the permissions list. Events require this permission to manage their webhook subscriptions.
6. Choose an expiration, create the key, and copy it when displayed.

## Connecting

1. Navigate to Apps and search for Blackbird. Select the Blackbird App.
2. Click _Add connection_
3. Give your connection a name.
4. Select the _API Key_ connection type.
5. Under _API Key_, paste the key you just created.
6. Click _Connect_.

For an existing legacy API token, select _Legacy API Key_, choose the _Instance_, and enter the token under _API token_.

## Actions

### Admin

- **Search notifications** Gets the latest notifications across all nests

### Nests

- **Search nests** Searches all nests
- **Get nest** Gets details about a specific nest

### Birds

- **Search birds** Searches for birds in a specific nest
    Advanced settings:
  - **Trigger type**: Filter birds by trigger type.
  - **Status**: Filter birds by status.
- **Get bird** Gets details about a specific bird
- **Search bird logs** Gets logs for a specific bird
- **Fly bird** Starts a flight for a published bird with a manual trigger

### Flights

- **Search Flights** Searches for flights belonging to a specific bird
    Advanced settings:
  - **Minimum start date**: Filter flights that started on or after this date.
  - **Maximum start date**: Filter flights that started on or before this date.
- **Search other active flights** Checks whether the current bird has other active flights and outputs their IDs
- **Get Flight** Gets details about a specific flight
- **Get Flight Logs** Gets logs for a specific flight

## Events

The connection's API key must have **Webhooks manage** selected at the bottom of the permissions list for events to work. For events scoped to a Nest, the key must also have access to that Nest.

### Birds

- **On Bird activated** On a bird being activated
- **On Bird published** On a bird being published
- **On Bird suspended** On a bird being suspended

### Flights

- **On Flight started** On a flight being started
    Advanced settings:
  - **Nest ID**: Limit events to flights in a specific nest.
  - **Bird IDs**: Limit events to specific birds.
  - **Bird status**: Limit events to flights whose birds have a specific status.
- **On Flight succeeded** On a flight succeeding
- **On Flight failed** On a flight failing

### Nests

- **On Nest created** On a nest being created
- **On Nest deleted** On a nest being deleted
- **On user added to Nest** On a user being added to a nest
- **On user removed from Nest** On a user being removed from a nest

### Notifications

- **On Notification received** On a notification being received
    Advanced settings:
  - **Notification type**: Limit events to a specific notification type.

## Examples

### Error handling
![1721141187211](image/README/1721141187211.png)

This incredibly simple Bird will send a notification in Slack when any Flight fails. This can be useful for alerting people about possible issues. An alternative, or suplementary action to Slack would be logging a ticket in f.e. Jira.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
