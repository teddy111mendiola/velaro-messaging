pipeline {
  agent any
  environment {
    VITE_AUTH_URL='https://console-staging.velaro.com'
    VITE_API_URL='https://velaro-messaging-api-staging.azurewebsites.net'
    VITE_MAIN_API_URL='https://api-main-staging.velaro.com'
    VITE_FACEBOOK_APP_ID='367830071492116'
    VITE_LIVE_CHAT_URL='https://console-staging.velaro.com'
    VITE_ADMIN_URL='https://admin-staging.velaro.com'
    VITE_CONTACT_CENTER_URL='https://contactcenter-staging.velaro.com'
    VITE_MESSENGER_HOST='https://messaging-staging.velaro.com'
    VITE_MESSENGER_PREVIEW_URL = 'https://messaging-staging.velaro.com/messenger/preview.js'
    VITE_MESSENGER_EMBED_URL = 'https://messaging-staging.velaro.com/messenger/embed.js'
    PUBLISH_PROFILE_PATH = 'c:\\\\velaro\\PublishProfiles\\staging\\messaging.pubxml'
    ASPNETCORE_ENVIRONMENT = 'Staging'
    MESSAGING_STORAGE_CONNECTION_STRING = credentials('messaging-storage-constr-staging')
    CONFIG_STORAGE_CONNECTION_STRING = credentials('config-storage-constr-staging')
    CONFIG_STORAGE_CONTAINER_NAME = 'appsettings'
    NUGET_PACKAGES = 'C:\\NugetPackageCache'
    WEBJOB_PUBLISH_PROFILE_PATH = 'c:\\\\velaro\\PublishProfiles\\staging\\velaro-messaging-webjobs.pubxml'
  }
  stages {
    stage('Build client') {
      steps {
        bat 'deployment/scripts/build_client.bat'
      }
    }
    stage('Build messenger') {
      steps {
        bat 'deployment/scripts/build_messenger.bat'
      }
    }
    stage('Build server') {
      steps {
        bat 'deployment/scripts/build_server.bat'
      }
    }
    stage('Migrate') {
      steps {
        bat 'deployment/scripts/migrate.bat'
      }
    }
    stage('Deploy') {
      steps {
        bat 'deployment/scripts/deploy.bat'
      }
    }
    // stage('Deploy webjob') {
    //   steps {
    //     bat 'deployment/scripts/deploy_webjob.bat'
    //   }
    // }
  }
}
